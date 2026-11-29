using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TUnlockSystemOptionUnion
{
	public TUnlockSystemOption Type { get; set; }

	public object Value { get; set; }

	public TUnlockSystemOptionUnion()
	{
		Type = TUnlockSystemOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUnlockAchievementSystemItemT AsIUnlockAchievementSystemItem()
	{
		return As<IUnlockAchievementSystemItemT>();
	}

	public static TUnlockSystemOptionUnion FromIUnlockAchievementSystemItem(IUnlockAchievementSystemItemT _iunlockachievementsystemitem)
	{
		return new TUnlockSystemOptionUnion
		{
			Type = TUnlockSystemOption.IUnlockAchievementSystemItem,
			Value = _iunlockachievementsystemitem
		};
	}

	public IUnlockAtlasSystemItemT AsIUnlockAtlasSystemItem()
	{
		return As<IUnlockAtlasSystemItemT>();
	}

	public static TUnlockSystemOptionUnion FromIUnlockAtlasSystemItem(IUnlockAtlasSystemItemT _iunlockatlassystemitem)
	{
		return new TUnlockSystemOptionUnion
		{
			Type = TUnlockSystemOption.IUnlockAtlasSystemItem,
			Value = _iunlockatlassystemitem
		};
	}

	public IUnLockCookSystemItemT AsIUnLockCookSystemItem()
	{
		return As<IUnLockCookSystemItemT>();
	}

	public static TUnlockSystemOptionUnion FromIUnLockCookSystemItem(IUnLockCookSystemItemT _iunlockcooksystemitem)
	{
		return new TUnlockSystemOptionUnion
		{
			Type = TUnlockSystemOption.IUnLockCookSystemItem,
			Value = _iunlockcooksystemitem
		};
	}

	public IUnLockDangoCollectSystemItemT AsIUnLockDangoCollectSystemItem()
	{
		return As<IUnLockDangoCollectSystemItemT>();
	}

	public static TUnlockSystemOptionUnion FromIUnLockDangoCollectSystemItem(IUnLockDangoCollectSystemItemT _iunlockdangocollectsystemitem)
	{
		return new TUnlockSystemOptionUnion
		{
			Type = TUnlockSystemOption.IUnLockDangoCollectSystemItem,
			Value = _iunlockdangocollectsystemitem
		};
	}

	public IUnlockPhotoMemoryCollectSystemItemT AsIUnlockPhotoMemoryCollectSystemItem()
	{
		return As<IUnlockPhotoMemoryCollectSystemItemT>();
	}

	public static TUnlockSystemOptionUnion FromIUnlockPhotoMemoryCollectSystemItem(IUnlockPhotoMemoryCollectSystemItemT _iunlockphotomemorycollectsystemitem)
	{
		return new TUnlockSystemOptionUnion
		{
			Type = TUnlockSystemOption.IUnlockPhotoMemoryCollectSystemItem,
			Value = _iunlockphotomemorycollectsystemitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUnlockSystemOptionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUnlockSystemOption.IUnlockAchievementSystemItem => IUnlockAchievementSystemItem.Pack(builder, _o.AsIUnlockAchievementSystemItem()).Value, 
			TUnlockSystemOption.IUnlockAtlasSystemItem => IUnlockAtlasSystemItem.Pack(builder, _o.AsIUnlockAtlasSystemItem()).Value, 
			TUnlockSystemOption.IUnLockCookSystemItem => IUnLockCookSystemItem.Pack(builder, _o.AsIUnLockCookSystemItem()).Value, 
			TUnlockSystemOption.IUnLockDangoCollectSystemItem => IUnLockDangoCollectSystemItem.Pack(builder, _o.AsIUnLockDangoCollectSystemItem()).Value, 
			TUnlockSystemOption.IUnlockPhotoMemoryCollectSystemItem => IUnlockPhotoMemoryCollectSystemItem.Pack(builder, _o.AsIUnlockPhotoMemoryCollectSystemItem()).Value, 
			_ => 0, 
		};
	}
}
