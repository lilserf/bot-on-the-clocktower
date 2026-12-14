using System.Threading.Tasks;

namespace Bot.Api
{
    public interface IRole: IMentionable
	{
		public string Name { get; }

		public bool IsThisBot { get; }

		public Task DeleteAsync();
	}
}
