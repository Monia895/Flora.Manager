using FloraManager.DTOs;
using FloraManager.Models;
using Riok.Mapperly.Abstractions;

namespace FloraManager.Mappers
{
    [Mapper]
    public partial class CareProductMapper
    {
        public partial CareProduct CreateDtoToCareProduct(CreateCareProductDto dto);
    }
}