using Model;
using Shared;

namespace Presenter
{
    static class RecordMapping
    {
        internal static RecordDto ToDto(Record r)
        {
            RecordDto x = new RecordDto();
            x.ID = r.ID;
            x.Name = r.Name;
            x.Age = r.Age;
            x.Date = r.Date;
            x.Cause = r.Cause;
            x.Cell = r.Cell;
            return x;
        }
    }
}
