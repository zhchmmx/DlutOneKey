using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DlutOneKey.Web
{
    public class AutoSelect
    {
        private static CancellationTokenSource _cts;

        public static void StartAutoSelect(Operations operations, List<string> classIds)
        {
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            Task.Run(async () =>
            {
                foreach (var classId in classIds)
                {
                    if (token.IsCancellationRequested)
                        break;

                    operations.SelectClassByClassId(classId);
                    string result = operations.GetSelectResult();
                    Console.WriteLine($"{classId} {result}。");

                    if (result.Contains("选课成功"))
                    {
                        Console.WriteLine($"S{classId} 选课成功。停止继续自动选课。");
                        break;
                    }

                    operations.ClickCloseButton();

                    try
                    {
                        await Task.Delay(1000, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        public static void StopAutoSelect()
        {
            _cts?.Cancel();
        }
    }
}
