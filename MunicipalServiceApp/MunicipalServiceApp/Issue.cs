using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public enum IssueStatus
    {
        Pending,
        InProgress,
        Resolved
    }

    public class Issue
    {
        public int Id { get; set; } // Unique identifier
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string AttachmentPath { get; set; }
        public IssueStatus Status { get; set; }
    }
}
