using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSplineMoveModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSplineMoveModel ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSplineMoveModel.NONE;
			}
			return (TSplineMoveModel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableSplineMoveModel GetRootAsIEnableSplineMoveModel(ByteBuffer _bb)
	{
		return GetRootAsIEnableSplineMoveModel(_bb, default);
	}

	public static IEnableSplineMoveModel GetRootAsIEnableSplineMoveModel(ByteBuffer _bb, IEnableSplineMoveModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSplineMoveModel __assign(int _i, ByteBuffer _bb)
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

	public ICloseSplineMove ConfigAsICloseSplineMove()
	{
		return this.Config<ICloseSplineMove>().Value;
	}

	public IOpenSplineMove ConfigAsIOpenSplineMove()
	{
		return this.Config<IOpenSplineMove>().Value;
	}

	public static Offset<IEnableSplineMoveModel> CreateIEnableSplineMoveModel(FlatBufferBuilder builder, TSplineMoveModel Config_type = TSplineMoveModel.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIEnableSplineMoveModel(builder);
	}

	public static void StartIEnableSplineMoveModel(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSplineMoveModel configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IEnableSplineMoveModel> EndIEnableSplineMoveModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSplineMoveModel>(builder.EndTable());
	}

	public IEnableSplineMoveModelT UnPack()
	{
		IEnableSplineMoveModelT enableSplineMoveModelT = new IEnableSplineMoveModelT();
		UnPackTo(enableSplineMoveModelT);
		return enableSplineMoveModelT;
	}

	public void UnPackTo(IEnableSplineMoveModelT _o)
	{
		_o.Config = new TSplineMoveModelUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSplineMoveModel.ICloseSplineMove:
			_o.Config.Value = (this.Config<ICloseSplineMove>().HasValue ? this.Config<ICloseSplineMove>().Value.UnPack() : null);
			break;
		case TSplineMoveModel.IOpenSplineMove:
			_o.Config.Value = (this.Config<IOpenSplineMove>().HasValue ? this.Config<IOpenSplineMove>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnableSplineMoveModel> Pack(FlatBufferBuilder builder, IEnableSplineMoveModelT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSplineMoveModel config_type = ((_o.Config != null) ? _o.Config.Type : TSplineMoveModel.NONE);
		int configOffset = ((_o.Config != null) ? TSplineMoveModelUnion.Pack(builder, _o.Config) : 0);
		return CreateIEnableSplineMoveModel(builder, config_type, configOffset);
	}
}
