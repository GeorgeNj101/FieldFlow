using FieldFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FieldFlow.Api.Data;

/// <summary>Fixed reference rows, inserted by a migration so work orders have something to link to.</summary>
public static class SampleData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Technician>().HasData(
            new Technician { Id = 1, Name = "Ana Reyes", Trade = Trade.HVAC },
            new Technician { Id = 2, Name = "Marcus Cole", Trade = Trade.Plumbing },
            new Technician { Id = 3, Name = "Priya Shah", Trade = Trade.Controls });

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Rooftop Unit 1", Location = "Building A, Roof", Model = "RTU-50" },
            new Equipment { Id = 2, Name = "Boiler 1", Location = "Building A, Basement", Model = "BLR-200" },
            new Equipment { Id = 3, Name = "Chiller 2", Location = "Building B, Mechanical Room" });
    }
}
