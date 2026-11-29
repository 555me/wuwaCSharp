using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TModifyActorMaterialParamBySplineProgress ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TModifyActorMaterialParamBySplineProgress.NONE;
			}
			return (TModifyActorMaterialParamBySplineProgress)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyActorMaterialParamBySplineProgress GetRootAsIModifyActorMaterialParamBySplineProgress(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgress(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgress GetRootAsIModifyActorMaterialParamBySplineProgress(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IModifyActorMaterialParamBySplineProgressEnterSpline ConfigAsIModifyActorMaterialParamBySplineProgressEnterSpline()
	{
		return this.Config<IModifyActorMaterialParamBySplineProgressEnterSpline>().Value;
	}

	public IModifyActorMaterialParamBySplineProgressExitSpline ConfigAsIModifyActorMaterialParamBySplineProgressExitSpline()
	{
		return this.Config<IModifyActorMaterialParamBySplineProgressExitSpline>().Value;
	}

	public static Offset<IModifyActorMaterialParamBySplineProgress> CreateIModifyActorMaterialParamBySplineProgress(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgress Config_type = TModifyActorMaterialParamBySplineProgress.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIModifyActorMaterialParamBySplineProgress(builder);
	}

	public static void StartIModifyActorMaterialParamBySplineProgress(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgress configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IModifyActorMaterialParamBySplineProgress> EndIModifyActorMaterialParamBySplineProgress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyActorMaterialParamBySplineProgress>(builder.EndTable());
	}

	public IModifyActorMaterialParamBySplineProgressT UnPack()
	{
		IModifyActorMaterialParamBySplineProgressT modifyActorMaterialParamBySplineProgressT = new IModifyActorMaterialParamBySplineProgressT();
		UnPackTo(modifyActorMaterialParamBySplineProgressT);
		return modifyActorMaterialParamBySplineProgressT;
	}

	public void UnPackTo(IModifyActorMaterialParamBySplineProgressT _o)
	{
		_o.Config = new TModifyActorMaterialParamBySplineProgressUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressEnterSpline:
			_o.Config.Value = (this.Config<IModifyActorMaterialParamBySplineProgressEnterSpline>().HasValue ? this.Config<IModifyActorMaterialParamBySplineProgressEnterSpline>().Value.UnPack() : null);
			break;
		case TModifyActorMaterialParamBySplineProgress.IModifyActorMaterialParamBySplineProgressExitSpline:
			_o.Config.Value = (this.Config<IModifyActorMaterialParamBySplineProgressExitSpline>().HasValue ? this.Config<IModifyActorMaterialParamBySplineProgressExitSpline>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IModifyActorMaterialParamBySplineProgress> Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TModifyActorMaterialParamBySplineProgress config_type = ((_o.Config != null) ? _o.Config.Type : TModifyActorMaterialParamBySplineProgress.NONE);
		int configOffset = ((_o.Config != null) ? TModifyActorMaterialParamBySplineProgressUnion.Pack(builder, _o.Config) : 0);
		return CreateIModifyActorMaterialParamBySplineProgress(builder, config_type, configOffset);
	}
}
