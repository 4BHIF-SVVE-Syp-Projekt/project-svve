using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Data.Configurations;

public class BenutzerConfiguration : IEntityTypeConfiguration<Benutzer>
{
    public const int LokAdresseMinimum = 1;
    public const int LokAdresseMaximum = 9999;

    public void Configure(EntityTypeBuilder<Benutzer> benutzer)
    {
        benutzer.ToTable("Benutzer", table =>
        {
            table.HasCheckConstraint("CK_Benutzer_Rolle", "[Rolle] in ('Mitglied', 'Admin')");
            table.HasCheckConstraint("CK_Benutzer_Sprache", "[Sprache] in ('de', 'en', 'hu')");
            table.HasCheckConstraint("CK_Benutzer_Login", "[PasswortHash] is not null or [GoogleID] is not null");
            table.HasCheckConstraint("CK_Benutzer_LokAdressen",
                $"([LokAdresseVon] is null and [LokAdresseBis] is null) or " +
                $"([LokAdresseVon] between {LokAdresseMinimum} and {LokAdresseMaximum} and " +
                $"[LokAdresseBis] between {LokAdresseMinimum} and {LokAdresseMaximum} and " +
                "[LokAdresseVon] <= [LokAdresseBis])");
        });

        benutzer.HasKey(b => b.BenutzerID);

        benutzer.Property(b => b.Benutzername).HasMaxLength(50).IsRequired();
        benutzer.HasIndex(b => b.Benutzername).IsUnique();

        benutzer.Property(b => b.Vorname).HasMaxLength(50).IsRequired();
        benutzer.Property(b => b.Nachname).HasMaxLength(50).IsRequired();

        benutzer.Property(b => b.Email).HasMaxLength(255).IsRequired();
        benutzer.HasIndex(b => b.Email).IsUnique();

        benutzer.Property(b => b.PasswortHash).HasMaxLength(255);

        benutzer.Property(b => b.GoogleID).HasMaxLength(255);
        benutzer.HasIndex(b => b.GoogleID).IsUnique();

        benutzer.Property(b => b.Rolle)
            .HasConversion<string>()
            .HasMaxLength(10);

        benutzer.Property(b => b.Beitrittsdatum)
            .HasColumnType("date")
            .HasDefaultValueSql("cast(getdate() as date)")
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Throw);

        benutzer.Property(b => b.Sprache)
            .HasColumnType("char(2)")
            .HasDefaultValue("de");

        benutzer.Property(b => b.ZuegeOeffentlich).HasDefaultValue(false);

        benutzer.HasData(SeedDaten.Benutzer);
    }
}
