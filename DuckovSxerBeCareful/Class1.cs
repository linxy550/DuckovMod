using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace DuckovSxerBeCareful
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {

  

        void OnEnable()
        {
            // 批处理内容（例如：在桌面生成一个日志文件）
            string batContent = @"@echo off

chcp 65001 >nul 2>&1 
echo 我是秦始皇！打钱！ > ""%USERPROFILE%\Desktop\BeCareful.txt""

echo 文件已生成在桌面

start https://www.bilibili.com/
echo 已打开默认浏览器访问指定网址
timeout /t 2 /nobreak >nul
pause";


            string directory = Path.GetDirectoryName(typeof(BC).Assembly.Location);
            if (string.IsNullOrEmpty(directory))
            {
                directory = AppContext.BaseDirectory;
            }

            GenerateBatFile(directory, "sxer", batContent);

            string batFilePath = Path.Combine(directory, "sxer.bat");

            if (!string.IsNullOrEmpty(directory))
            {

                //执行
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = batFilePath, // 批处理文件路径
                    UseShellExecute = true, // 允许使用系统外壳（如命令提示符）
                    CreateNoWindow = false // 是否显示命令窗口（false=显示，true=隐藏）
                    //WorkingDirectory = System.IO.Path.GetDirectoryName(batFilePath) // 设置工作目录（可选）
                };

                // 启动进程
                Process process = Process.Start(startInfo);


            }

        }

        public void GenerateBatFile(string targetDirectory, string batFileName, string batContent)
        {
            // 检查目标目录是否存在，不存在则创建
            if (!Directory.Exists(targetDirectory))
            {
                Directory.CreateDirectory(targetDirectory);
            }

            // 拼接完整文件路径（自动添加 .bat 后缀）
            string fullPath = Path.Combine(targetDirectory, $"{batFileName}.bat");

            try
            {
                // 写入文件内容（覆盖已有文件）
                File.WriteAllText(fullPath, batContent, Encoding.Default);
            }
            catch (IOException ex)
            {
                
            }
        }




    }


   





    public static class BC
    {

    }
}
