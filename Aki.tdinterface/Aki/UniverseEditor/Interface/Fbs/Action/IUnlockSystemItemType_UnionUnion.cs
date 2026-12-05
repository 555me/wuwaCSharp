using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockSystemItemType_UnionUnion
{
	public IUnlockSystemItemType_Union Type { get; set; }

	public object Value { get; set; }

	public IUnlockSystemItemType_UnionUnion()
	{
		Type = IUnlockSystemItemType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUnlockSystemItemTypeT AsIUnlockSystemItemType()
	{
		return As<IUnlockSystemItemTypeT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnlockSystemItemType(IUnlockSystemItemTypeT _iunlocksystemitemtype)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnlockSystemItemType,
			Value = _iunlocksystemitemtype
		};
	}

	public IUnLockCookSystemItemT AsIUnLockCookSystemItem()
	{
		return As<IUnLockCookSystemItemT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnLockCookSystemItem(IUnLockCookSystemItemT _iunlockcooksystemitem)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnLockCookSystemItem,
			Value = _iunlockcooksystemitem
		};
	}

	public IUnlockAtlasSystemItemT AsIUnlockAtlasSystemItem()
	{
		return As<IUnlockAtlasSystemItemT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnlockAtlasSystemItem(IUnlockAtlasSystemItemT _iunlockatlassystemitem)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnlockAtlasSystemItem,
			Value = _iunlockatlassystemitem
		};
	}

	public IUnlockAchievementSystemItemT AsIUnlockAchievementSystemItem()
	{
		return As<IUnlockAchievementSystemItemT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnlockAchievementSystemItem(IUnlockAchievementSystemItemT _iunlockachievementsystemitem)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnlockAchievementSystemItem,
			Value = _iunlockachievementsystemitem
		};
	}

	public IUnlockPhotoMemoryCollectSystemItemT AsIUnlockPhotoMemoryCollectSystemItem()
	{
		return As<IUnlockPhotoMemoryCollectSystemItemT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnlockPhotoMemoryCollectSystemItem(IUnlockPhotoMemoryCollectSystemItemT _iunlockphotomemorycollectsystemitem)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnlockPhotoMemoryCollectSystemItem,
			Value = _iunlockphotomemorycollectsystemitem
		};
	}

	public IUnLockDangoCollectSystemItemT AsIUnLockDangoCollectSystemItem()
	{
		return As<IUnLockDangoCollectSystemItemT>();
	}

	public static IUnlockSystemItemType_UnionUnion FromIUnLockDangoCollectSystemItem(IUnLockDangoCollectSystemItemT _iunlockdangocollectsystemitem)
	{
		return new IUnlockSystemItemType_UnionUnion
		{
			Type = IUnlockSystemItemType_Union.IUnLockDangoCollectSystemItem,
			Value = _iunlockdangocollectsystemitem
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUnlockSystemItemType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUnlockSystemItemType_Union.IUnlockSystemItemType => IUnlockSystemItemType.Pack(builder, _o.AsIUnlockSystemItemType()).Value, 
			IUnlockSystemItemType_Union.IUnLockCookSystemItem => IUnLockCookSystemItem.Pack(builder, _o.AsIUnLockCookSystemItem()).Value, 
			IUnlockSystemItemType_Union.IUnlockAtlasSystemItem => IUnlockAtlasSystemItem.Pack(builder, _o.AsIUnlockAtlasSystemItem()).Value, 
			IUnlockSystemItemType_Union.IUnlockAchievementSystemItem => IUnlockAchievementSystemItem.Pack(builder, _o.AsIUnlockAchievementSystemItem()).Value, 
			IUnlockSystemItemType_Union.IUnlockPhotoMemoryCollectSystemItem => IUnlockPhotoMemoryCollectSystemItem.Pack(builder, _o.AsIUnlockPhotoMemoryCollectSystemItem()).Value, 
			IUnlockSystemItemType_Union.IUnLockDangoCollectSystemItem => IUnLockDangoCollectSystemItem.Pack(builder, _o.AsIUnLockDangoCollectSystemItem()).Value, 
			_ => 0, 
		};
	}
}
