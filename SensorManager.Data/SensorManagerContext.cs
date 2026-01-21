namespace SensorManager.Context
{
    using Sensor;
    using Sensor.Property;

    /// <summary>
    /// Database context for the SensorManager application.
    /// </summary>
    public class SensorManagerContext : DbContext
    {
        public SensorManagerContext(DbContextOptions<SensorManagerContext> options)
            : base(options)
        {
        }

        public DbSet<Sensor> Sensors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Sensor
            modelBuilder.Entity<Sensor>(sensor =>
            {
                sensor
                    .HasDiscriminator(s => s.Type)
                    .HasValue<AnalogSensor>(SensorType.Analog)
                    .HasValue<DigitalSensor>(SensorType.Digital);

                sensor.HasIndex(s => s.Tag).IsUnique();

                sensor.Property(s => s.Type).HasConversion<string>();

                sensor.HasMany(s => s.Properties)
                    .WithOne()
                    .HasForeignKey("SensorId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });
            #endregion

            #region SensorProperty
            modelBuilder.Entity<SensorProperty>(property =>
            {
                property.Property(p => p.Tag).HasConversion<string>();

                property.HasIndex("Tag", "SensorId").IsUnique();
            });
            #endregion
        }
    }
}
