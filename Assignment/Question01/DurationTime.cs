using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Question01
{
    public class DurationTime:ISubtractionOperators<DurationTime,DurationTime,DurationTime>,IComparable<DurationTime>
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public DurationTime(int hours, int minutes, int seconds)
        {
            if (hours < 0 || minutes < 0 || seconds < 0)
            {
                Console.WriteLine("Invalid Negative Input");
            }

            else if (minutes >= 60 || seconds >= 60)
            {
                Console.WriteLine("Invalid Duration");
            }
            else
            {
                Hours = hours;
                Minutes = minutes;
                Seconds = seconds;
            }

        }

        public DurationTime(int? totalSeconds)
        {
            if (totalSeconds <= 0)
            {
                Console.WriteLine("Invalid Empty or Negative Input\n");
            }
            else
            {
                (Hours, Minutes, Seconds) = getDurationByTotalSeconds(totalSeconds ?? 0);

            }


        }



        private (int, int, int) getDurationByTotalSeconds(int totalSeconds)
        {
            int hours = 0, minutes = 0, seconds = 0;

            while (totalSeconds != 0)
            {
                if (totalSeconds >= 3600)
                {
                    hours += totalSeconds / 3600;
                    totalSeconds = totalSeconds % 3600;
                    continue;


                }
                else if (totalSeconds < 3600 && totalSeconds >= 60)
                {
                    minutes += totalSeconds / 60;
                    totalSeconds = totalSeconds % 60;
                    continue;

                }
                else
                {
                    seconds = totalSeconds;
                    totalSeconds = 0;

                }
            }
            return (hours, minutes, seconds);
        }

        public int CompareTo(DurationTime? other)
        {
            int totalsecondsOfInstance= GetTotalSeconds(this);
            int totalsecondsOFOther=GetTotalSeconds(other);
            if (totalsecondsOfInstance > totalsecondsOFOther) return 1;
            else if (totalsecondsOfInstance < totalsecondsOFOther) return -1;
            else return 0;

        }
        public int GetTotalSeconds(DurationTime? durationTime)
        {
            if (durationTime is null) return 0;
            return durationTime.Hours * 60 * 60 + durationTime.Minutes * 60+Seconds;
        }
        public static int  GetTotalSeconds(int hours,int minutes,int seconds)
        {
            return hours * 60 * 60 + minutes * 60+seconds;
        }

        public static DurationTime operator -(DurationTime left, DurationTime right)
        {
            if(left is null || right is null)
            {
                 return new DurationTime(0, 0, 0);
            }
            int hours,minutes, seconds;

            if(left.CompareTo(right) > 0)
            {
                hours = left.Hours-right.Hours;
                minutes = left.Minutes-right.Minutes;
                seconds = left.Seconds-right.Seconds;
                int totalSeconds = GetTotalSeconds(hours, minutes, seconds);
                return new DurationTime(totalSeconds);
            }
            else if(left.CompareTo(right) == 0)
            {
                return new DurationTime(0,0,0);

            }
            else
            {
                hours = right.Hours - left.Hours;
                minutes = right.Minutes - left.Minutes;
                seconds = right.Seconds - left.Seconds;
                int totalSeconds = GetTotalSeconds(hours, minutes, seconds);
                return new DurationTime(totalSeconds);

            }

        }
        public override string ToString()
        {
            return $"Hourse:{Hours},Minutes:{Minutes},Seconds:{Seconds}";
        }
    }
}
