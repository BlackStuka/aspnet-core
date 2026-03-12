using System.Collections.Generic;
using Abp;
using StudyDemo.Chat.Dto;
using StudyDemo.Dto;

namespace StudyDemo.Chat.Exporting
{
    public interface IChatMessageListExcelExporter
    {
        FileDto ExportToFile(UserIdentifier user, List<ChatMessageExportDto> messages);
    }
}
