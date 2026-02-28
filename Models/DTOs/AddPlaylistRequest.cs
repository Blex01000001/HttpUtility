using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpUtility.Models.DTOs
{
    public class AddPlaylistRequest
    {

        public Snippet snippet { get; set; }
        public Status status { get; set; }

        public class Snippet
        {
            public string title { get; set; }
            public string description { get; set; }
        }

        public class Status
        {
            public string privacyStatus { get; set; }
        }

    }
}
