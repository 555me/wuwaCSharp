using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IProjectionMachine : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IProjectionMachine Instance;

	private IProjectionMachinePhotoFilter? _PhotoFilterCache;

	private bool _PhotoFilterInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int ItemId => Instance.ItemId;

	public virtual string PhotoAsset => Instance.PhotoAsset;

	public virtual bool? HideFixedPhoto
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HideFixedPhoto;
		}
	}

	public virtual IProjectionMachinePhotoFilter? PhotoFilter
	{
		get
		{
			if (_PhotoFilterInited)
			{
				return _PhotoFilterCache;
			}
			_PhotoFilterInited = true;
			_PhotoFilterCache = IProjectionMachinePhotoFilter.Create(Instance.PhotoFilter);
			return _PhotoFilterCache;
		}
	}

	public static IProjectionMachine Create(Aki.UniverseEditor.Interface.Fbs.Action.IProjectionMachine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProjectionMachine
		{
			Instance = instance.Value
		};
	}
}
