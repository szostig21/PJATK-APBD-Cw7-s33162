namespace ComputerComponentsApi.DTOs;

public class PcDetailsDto : PcListDto
{
    public List<PcComponentDto> Components { get; set; } = new();
}