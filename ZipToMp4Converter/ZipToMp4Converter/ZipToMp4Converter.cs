using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using FFMpegCore;
using FFMpegCore.Enums;

namespace ZipToMp4Converter
{
    public partial class ZipToMp4Converter : Form
    {
        public ZipToMp4Converter()
        {
            InitializeComponent();
        }

        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Filter = "ZIP Files (*.zip)|*.zip";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in ofd.FileNames)
                    {
                        if (!lstFiles.Items.Contains(file))
                        {
                            lstFiles.Items.Add(file);
                        }
                    }
                }
            }
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            if (lstFiles.Items.Count == 0)
            {
                MessageBox.Show("변환할 ZIP 파일을 추가해주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 작업 중 중복 클릭 방지
            btnConvert.Enabled = false;
            btnAddFiles.Enabled = false;

            try
            {
                foreach (string zipPath in lstFiles.Items)
                {
                    // UI 응답성 유지를 위해 백그라운드에서 실행
                    await Task.Run(() => ProcessZipFileToMp4(zipPath));
                }

                MessageBox.Show("모든 변환 작업이 완료되었습니다.", "완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"에러 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConvert.Enabled = true;
                btnAddFiles.Enabled = true;
            }
        }

        private void ProcessZipFileToMp4(string zipFilePath)
        {
            // 임시 작업 폴더 생성
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            try
            {
                // [Step 1] 압축 해제
                ZipFile.ExtractToDirectory(zipFilePath, tempDir);

                // [Step 2] 이미지 파일 검색 및 정렬 (이름 기준)
                var imageFiles = Directory.GetFiles(tempDir)
                    .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(f => f)
                    .ToList();

                if (imageFiles.Count == 0) return;

                // [Step 3] FFmpeg 이미지 시퀀스 패턴에 맞게 파일명 일괄 변경 (예: frame_00000.jpg)
                string ext = Path.GetExtension(imageFiles.First());
                for (int i = 0; i < imageFiles.Count; i++)
                {
                    string newFileName = $"frame_{i:D5}{ext}";
                    string newPath = Path.Combine(tempDir, newFileName);
                    File.Move(imageFiles[i], newPath);
                }

                // [Step 4] MP4 변환 설정 및 실행
                string outputMp4Path = Path.ChangeExtension(zipFilePath, ".mp4");
                string inputPattern = Path.Combine(tempDir, $"frame_%05d{ext}");

                FFMpegArguments
                    .FromFileInput(inputPattern, verifyExists: false, options => options
                        .WithFramerate(12)) // 요구사항: 12 FPS
                    .OutputToFile(outputMp4Path, overwrite: true, options => options
                        .WithVideoCodec(VideoCodec.LibX264)
                        .WithConstantRateFactor(21)
                        .WithCustomArgument("-pix_fmt yuv420p")
                        // 추가된 부분: 가로/세로가 홀수일 경우 가장 가까운 짝수로 내림(Truncate) 처리하는 필터
                        .WithCustomArgument("-vf \"scale=trunc(iw/2)*2:trunc(ih/2)*2\""))
                    .ProcessSynchronously();
            }
            finally
            {
                // [Step 5] 작업 완료 후 임시 폴더 삭제
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }
    }
}
