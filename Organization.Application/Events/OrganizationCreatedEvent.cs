using System;
using System.Collections.Generic;
using System.Text;

namespace Organization.Application.Events
{
    public class OrganizationCreatedEvent
    {
        public string OrganizationName { get; set; }
        public Guid OrganizationId { get; set; }

        public string AdminEmail { get; set; } = string.Empty;

        public string AdminFirstName { get; set; } = string.Empty;

        public string AdminLastName { get; set; } = string.Empty;
    }
}
