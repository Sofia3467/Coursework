namespace Coursework.ADO.NET
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Applications
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int RoleId { get; set; }

        public int BranchId { get; set; }

        [StringLength(20)]
        public string RoomNumber { get; set; }

        public int CategoryId { get; set; }

        public int SeverityId { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DesiredResolutionDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        public string Description { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Branches Branches { get; set; }

        public virtual ProblemCategories ProblemCategories { get; set; }

        public virtual Roles Roles { get; set; }

        public virtual ProblemSeverities ProblemSeverities { get; set; }

        public virtual Users Users { get; set; }
    }
}
