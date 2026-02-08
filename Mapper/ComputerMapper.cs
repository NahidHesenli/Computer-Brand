using ComputerBrand.Dtos;
using ComputerBrand.Models;
using System.Diagnostics;
using System.Runtime.Intrinsics.Arm;
using System.Xml.Linq;

namespace ComputerBrand.Mapper
{
    public static class ComputerMapper
    {
        public static Computer toComputerCreate(this ComputerCreate computer)
        {
            return new Computer
            {
                Name = computer.Name,
                Type = computer.Type,
                Cpu = computer.Cpu,
                Gpu = computer.Gpu,
                Processor = computer.Processor,
                Ram = computer.Ram,
                VRam = computer.VRam,
                Storage = computer.Storage,
                StorageType = computer.StorageType,
            };
        }
        public static ComputerRead toRead(this Computer computer)
        {
            return new ComputerRead
            {
                Id = computer.Id,
                Name = computer.Name,
                Type= computer.Type,
                Cpu = computer.Cpu,
                Gpu = computer.Gpu,
                Processor = computer.Processor,
                Ram = computer.Ram,
                VRam = computer.VRam,
                Storage = computer.Storage,
                StorageType = computer.StorageType,
                BrandName = computer.Brand?.Name ?? string.Empty


            };
        }
        public static void toEdit(this Computer computer, ComputerCreate computerEdit)
        {
            computer.Name = computerEdit.Name;
            computer.Type = computerEdit.Type;
            computer.Cpu = computerEdit.Cpu;
            computer.Gpu = computerEdit.Gpu;
            computer.Processor = computerEdit.Processor;
            computer.Ram = computerEdit.Ram;
            computer.VRam = computerEdit.VRam;
            computer.Storage = computerEdit.Storage;
            computer.StorageType = computerEdit.StorageType;
        }
    }
}
