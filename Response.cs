using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Response
    {
        public Dictionary<string,
            List<string>> Answers =
            new Dictionary<string,
            List<string>>();

        public Response()
        {
            // PHISHING
            Answers.Add(
                "phishing",
                new List<string>()
                {
                    "Phishing attacks trick users into sharing personal information.",
                    "Never click suspicious email links.",
                    "Check sender email addresses carefully."
                });

            // PASSWORDS
            Answers.Add(
                "password",
                new List<string>()
                {
                    "Use strong passwords with symbols and numbers.",
                    "Avoid using birthdays in passwords.",
                    "Enable two-factor authentication."
                });

            // VPN
            Answers.Add(
                "vpn",
                new List<string>()
                {
                    "VPN protects your online privacy.",
                    "Use a VPN on public WiFi.",
                    "VPN encrypts internet traffic."
                });

            // FIREWALL
            Answers.Add(
                "firewall",
                new List<string>()
                {
                    "Firewalls block malicious traffic.",
                    "Always keep your firewall enabled.",
                    "Firewalls help protect networks."
                });

            // CYBERSECURITY
            Answers.Add(
                "cybersecurity",
                new List<string>()
                {
                    "Cybersecurity protects systems from attacks.",
                    "Cybersecurity helps keep data safe.",
                    "Cybersecurity is important for online safety."
                });

            // MALWARE
            Answers.Add(
                "malware",
                new List<string>()
                {
                    "Malware is dangerous software.",
                    "Install antivirus software to stop malware.",
                    "Avoid downloading suspicious files."
                });

            // HACKING
            Answers.Add(
                "hacking",
                new List<string>()
                {
                    "Hackers try to gain unauthorized access.",
                    "Strong passwords reduce hacking risks.",
                    "Never share your login information."
                });
        }
    }
}
