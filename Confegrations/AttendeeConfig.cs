using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment02.Classes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment02.Confegrations
{
    internal class AttendeeConfig : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasIndex(a => a.Email).IsUnique();

            builder.Property(a => a.Email)
                   .IsRequired();

            builder.ToTable(t => t.HasCheckConstraint(
                              "CK_Attendee_Email",
                              "Email LIKE '%@%.%'"));

            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }
}
