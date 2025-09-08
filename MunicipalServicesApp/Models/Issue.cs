using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Models
{
    public enum IssueStage
    {
        Submitted = 0,
        Triaged = 1,
        Assigned = 2
    }

    public class Issue
    {
        public Guid Id { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public List<string> Attachments { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<IssueStage> StatusHistory { get; set; }

        public Issue()
        {
            Attachments = new List<string>();
            StatusHistory = new List<IssueStage>();
        }
    }
}

