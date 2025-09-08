using System.Collections.Generic;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Data
{
    // Simple in-memory repository for Part 1
    public static class IssueStore
    {
        private static readonly List<Issue> _issues = new List<Issue>();

        public static IReadOnlyList<Issue> All
        {
            get { return _issues.AsReadOnly(); }
        }

        public static void Add(Issue issue)
        {
            _issues.Add(issue);
        }

        public static void Clear()
        {
            _issues.Clear();
        }
    }
}
