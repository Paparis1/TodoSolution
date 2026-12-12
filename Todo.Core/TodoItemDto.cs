using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Core
{
    public record TodoItemDto(Guid Id, string Title, bool IsDone);
}
