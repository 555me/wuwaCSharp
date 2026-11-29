using Aki.Protocol;
using Cysharp.Threading.Tasks;

public interface IMapLoad
{
	UniTask Load(SceneInformation sceneInformation);
}
