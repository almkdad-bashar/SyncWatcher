using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1
{
    class DataPoint
    {
        public double offset;
        public double delay;
        public string IPAdress;
        public DateTime dateTime;

        public string actualString = string.Empty;
        public DataPoint(string result)
        {
            this.actualString = result;
            string[] lines = result.Split('\n');
            // Define a regular expression pattern
            string pattern = @"(\d{2}:\d{2}:\d{2}), d:([\+\-\d\.]+)s o:([\+\-\d\.]+)s";
            string pattern_IP = @"\b(?:[0-9]{1,3}\.){3}[0-9]{1,3}\b";

            string pattern_datetime = @"(\d{2}\.\d{2}.\d{4} \d{2}:\d{2}:\d{2})";

            // Match the pattern against the input string
            Match match = Regex.Match(lines[3], pattern);
            Match match_IP = Regex.Match(lines[0], pattern_IP);
            Match match_datetime = Regex.Match(lines[2], pattern_datetime);
            // Check if the pattern was matched
            if (match.Success && match_IP.Success && match_datetime.Success)
            {
                // Extract the values using group indexes
                string time = match.Groups[1].Value;
                double delay = double.Parse(match.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
                double offset = double.Parse(match.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);
                string IPAddress = match_IP.Groups[0].Value;

                string dateTimeString = match_datetime.Groups[1].Value;
                string format = "dd.MM.yyyy HH:mm:ss";

                DateTime.TryParseExact(dateTimeString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime datetime);
                datetime.ToString(System.Globalization.CultureInfo.InvariantCulture);

                this.offset = offset;
                this.delay = delay;
                this.dateTime = datetime;
                this.IPAdress = IPAddress;
            }
            else
            {
                //MessageBox.Show("Pattern not matched.");
            }

        }
    }



    internal class CommandRunner
    {


        public DataPoint dataPoint; 
        public CommandRunner(string IPAddress)
        {
            try
            {

                var p = new Process();
                string result = string.Empty;
                p.StartInfo.FileName = "cmd.exe";
                p.StartInfo.Arguments = $@"/c w32tm /stripchart /computer:{IPAddress} /packetinfo /period:2 /samples:1";
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardInput = false;
                p.StartInfo.UseShellExecute = false;


                // Attach event handler for output data received
                p.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        result += e.Data + '\n';
                    }
                };

                // Attach event handler for error data received
                p.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        result += e.Data.Append('\n');
                    }
                };

                p.Start();
                p.BeginErrorReadLine();
                p.BeginOutputReadLine();
                p.WaitForExit();

                dataPoint = new DataPoint(result);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Pattern not matched.");
            }
        }

    }
}
