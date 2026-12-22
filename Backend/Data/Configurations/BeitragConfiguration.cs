using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Data.Configurations;

public class BeitragConfiguration : IEntityTypeConfiguration<Beitrag>
{
    public void Configure(EntityTypeBuilder<Beitrag> beitrag)
    {
        beitrag.ToTable("Beitrag", table =>
            table.HasCheckConstraint("CK_Beitrag_Monat", "[Monat] between 1 and 12"));

        beitrag.HasKey(b => b.BeitragID);

        beitrag.Property(b => b.Jahr).HasColumnType("smallint");
        beitrag.Property(b => b.Monat).HasColumnType("tinyint");
        beitrag.Property(b => b.BezahltAm).HasColumnType("date");

        beitrag.HasIndex(b => new { b.BenutzerID, b.Jahr, b.Monat }).IsUnique();

        beitrag.HasOne(b => b.Benutzer)
            .WithMany(b => b.Beitraege)
            .HasForeignKey(b => b.BenutzerID)
            .OnDelete(DeleteBehavior.Cascade);

        beitrag.HasData(SeedDaten.Beitraege);
    }
}
