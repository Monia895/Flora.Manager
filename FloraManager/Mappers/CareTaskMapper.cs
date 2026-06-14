using FloraManager.DTOs;
using FloraManager.Models;
using Riok.Mapperly.Abstractions;

namespace FloraManager.Mappers
{
    [Mapper]
    public partial class CareTaskMapper
    {
        public partial CareTaskDto TaskToTaskDto(CareTask task);
        public partial CareTask CreateDtoToTask(CreateCareTaskDto dto);
    }
}