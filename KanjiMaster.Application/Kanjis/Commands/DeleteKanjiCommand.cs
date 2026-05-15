using MediatR;

namespace KanjiMaster.Application.Kanjis.Commands
{
    // IRequest<bool> trả về true nếu xóa thành công
    public class DeleteKanjiCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}