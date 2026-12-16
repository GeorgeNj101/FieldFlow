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
            new Technician { Id = 3, Name = "Priya Shah", Trade = Trade.Controls },
            // Named in sample-workorders-csv.csv. "Unknown Tech" is left out on purpose.
            new Technician { Id = 4, Name = "Maria Lopez", Trade = Trade.HVAC },
            new Technician { Id = 5, Name = "James Carter", Trade = Trade.HVAC });

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Rooftop Unit 1", Location = "Building A, Roof", Model = "RTU-50" },
            new Equipment { Id = 2, Name = "Boiler 1", Location = "Building A, Basement", Model = "BLR-200" },
            new Equipment { Id = 3, Name = "Chiller 2", Location = "Building B, Mechanical Room" },
            // Named in sample-workorders-csv.csv. "PUMP-4" is left out on purpose.
            new Equipment { Id = 4, Name = "RTU-1", Location = "Building C, Roof" },
            new Equipment { Id = 5, Name = "Boiler-2", Location = "Building C, Basement" },
            new Equipment { Id = 6, Name = "TSTAT-9", Location = "Building C, Lobby" },
            new Equipment { Id = 7, Name = "AHU-3", Location = "Building C, Mechanical Room" },
            new Equipment { Id = 8, Name = "CTRL-7", Location = "Building C, Controls Panel" });
    }
}
