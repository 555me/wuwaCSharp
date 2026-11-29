using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockAtlasSystemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockSystemItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockSystemItemType.CookSystem;
			}
			return (EUnlockSystemItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUnlockAtlasSystemOptionV2 UnlockOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TUnlockAtlasSystemOptionV2.NONE;
			}
			return (TUnlockAtlasSystemOptionV2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockAtlasSystemItem GetRootAsIUnlockAtlasSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnlockAtlasSystemItem(_bb, default);
	}

	public static IUnlockAtlasSystemItem GetRootAsIUnlockAtlasSystemItem(ByteBuffer _bb, IUnlockAtlasSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockAtlasSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UnlockOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUnlockGeographicalAtlasV2 UnlockOptionAsIUnlockGeographicalAtlasV2()
	{
		return this.UnlockOption<IUnlockGeographicalAtlasV2>().Value;
	}

	public IUnlockNounAtlasV2 UnlockOptionAsIUnlockNounAtlasV2()
	{
		return this.UnlockOption<IUnlockNounAtlasV2>().Value;
	}

	public IUnlockPanoramaAtlasV2 UnlockOptionAsIUnlockPanoramaAtlasV2()
	{
		return this.UnlockOption<IUnlockPanoramaAtlasV2>().Value;
	}

	public IUnlockPlotPhotoAtlasV2 UnlockOptionAsIUnlockPlotPhotoAtlasV2()
	{
		return this.UnlockOption<IUnlockPlotPhotoAtlasV2>().Value;
	}

	public static Offset<IUnlockAtlasSystemItem> CreateIUnlockAtlasSystemItem(FlatBufferBuilder builder, EUnlockSystemItemType Type = EUnlockSystemItemType.CookSystem, TUnlockAtlasSystemOptionV2 UnlockOption_type = TUnlockAtlasSystemOptionV2.NONE, int UnlockOptionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUnlockOption(builder, UnlockOptionOffset);
		AddUnlockOptionType(builder, UnlockOption_type);
		AddType(builder, Type);
		return EndIUnlockAtlasSystemItem(builder);
	}

	public static void StartIUnlockAtlasSystemItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockSystemItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUnlockOptionType(FlatBufferBuilder builder, TUnlockAtlasSystemOptionV2 unlockOptionType)
	{
		builder.AddByte(1, (byte)unlockOptionType, (byte)0);
	}

	public static void AddUnlockOption(FlatBufferBuilder builder, int unlockOptionOffset)
	{
		builder.AddOffset(2, unlockOptionOffset, 0);
	}

	public static Offset<IUnlockAtlasSystemItem> EndIUnlockAtlasSystemItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockAtlasSystemItem>(builder.EndTable());
	}

	public IUnlockAtlasSystemItemT UnPack()
	{
		IUnlockAtlasSystemItemT unlockAtlasSystemItemT = new IUnlockAtlasSystemItemT();
		UnPackTo(unlockAtlasSystemItemT);
		return unlockAtlasSystemItemT;
	}

	public void UnPackTo(IUnlockAtlasSystemItemT _o)
	{
		_o.Type = Type;
		_o.UnlockOption = new TUnlockAtlasSystemOptionV2Union();
		_o.UnlockOption.Type = UnlockOptionType;
		switch (UnlockOptionType)
		{
		case TUnlockAtlasSystemOptionV2.IUnlockGeographicalAtlasV2:
			_o.UnlockOption.Value = (this.UnlockOption<IUnlockGeographicalAtlasV2>().HasValue ? this.UnlockOption<IUnlockGeographicalAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockNounAtlasV2:
			_o.UnlockOption.Value = (this.UnlockOption<IUnlockNounAtlasV2>().HasValue ? this.UnlockOption<IUnlockNounAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockPanoramaAtlasV2:
			_o.UnlockOption.Value = (this.UnlockOption<IUnlockPanoramaAtlasV2>().HasValue ? this.UnlockOption<IUnlockPanoramaAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockPlotPhotoAtlasV2:
			_o.UnlockOption.Value = (this.UnlockOption<IUnlockPlotPhotoAtlasV2>().HasValue ? this.UnlockOption<IUnlockPlotPhotoAtlasV2>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IUnlockAtlasSystemItem> Pack(FlatBufferBuilder builder, IUnlockAtlasSystemItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TUnlockAtlasSystemOptionV2 unlockOption_type = ((_o.UnlockOption != null) ? _o.UnlockOption.Type : TUnlockAtlasSystemOptionV2.NONE);
		int unlockOptionOffset = ((_o.UnlockOption != null) ? TUnlockAtlasSystemOptionV2Union.Pack(builder, _o.UnlockOption) : 0);
		return CreateIUnlockAtlasSystemItem(builder, _o.Type, unlockOption_type, unlockOptionOffset);
	}
}
