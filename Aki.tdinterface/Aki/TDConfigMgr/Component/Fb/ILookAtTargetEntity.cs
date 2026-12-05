using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILookAtTargetEntity : ILookAtTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetEntity Instance;

	public override ELookAtTargetType Type => (ELookAtTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ILookAtTargetEntity Create(Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtTargetEntity
		{
			Instance = instance.Value
		};
	}
}
