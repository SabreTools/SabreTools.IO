using System;

namespace SabreTools.IO.Extensions
{
    public static class DateTimeExtensions
    {
        // <summary>
        /// Convert .NET DateTime to MS-DOS date format
        /// </summary>
        /// <remarks>Adapted from 7-zip Source Code: CPP/Windows/TimeUtils.cpp:FileTimeToDosTime</remarks>
        public static long ConvertToMsDosTimeFormat(this DateTime dateTime)
        {
            uint year = (uint)((dateTime.Year - 1980) % 128);
            uint mon = (uint)dateTime.Month;
            uint day = (uint)dateTime.Day;
            uint hour = (uint)dateTime.Hour;
            uint min = (uint)dateTime.Minute;
            uint sec = (uint)dateTime.Second;

            return (year << 25) | (mon << 21) | (day << 16) | (hour << 11) | (min << 5) | (sec >> 1);
        }

        /// <summary>
        /// Convert MS-DOS date format to .NET DateTime
        /// </summary>
        /// <remarks>Adapted from 7-zip Source Code: CPP/Windows/TimeUtils.cpp:DosTimeToFileTime</remarks>
        public static DateTime ConvertFromMsDosTimeFormat(this uint msDosDateTime)
        {
            return new DateTime(year: (int)(1980 + (msDosDateTime >> 25)),
                month: (int)((msDosDateTime >> 21) & 0xF),
                day: (int)((msDosDateTime >> 16) & 0x1F),
                hour: (int)((msDosDateTime >> 11) & 0x1F),
                minute: (int)((msDosDateTime >> 5) & 0x3F),
                second: (int)((msDosDateTime & 0x1F) * 2));
        }
    }
}
