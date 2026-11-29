using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGiantToggleModel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantToggleModel GetRootAsIGiantToggleModel(ByteBuffer _bb)
	{
		return GetRootAsIGiantToggleModel(_bb, default);
	}

	public static IGiantToggleModel GetRootAsIGiantToggleModel(ByteBuffer _bb, IGiantToggleModel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantToggleModel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantToggleModel> CreateIGiantToggleModel(FlatBufferBuilder builder, bool IsEnabled = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsEnabled(builder, IsEnabled);
		return EndIGiantToggleModel(builder);
	}

	public static void StartIGiantToggleModel(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsEnabled(FlatBufferBuilder builder, bool isEnabled)
	{
		builder.AddBool(0, isEnabled, false);
	}

	public static Offset<IGiantToggleModel> EndIGiantToggleModel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantToggleModel>(builder.EndTable());
	}

	public IGiantToggleModelT UnPack()
	{
		IGiantToggleModelT giantToggleModelT = new IGiantToggleModelT();
		UnPackTo(giantToggleModelT);
		return giantToggleModelT;
	}

	public void UnPackTo(IGiantToggleModelT _o)
	{
		_o.IsEnabled = IsEnabled;
	}

	public static Offset<IGiantToggleModel> Pack(FlatBufferBuilder builder, IGiantToggleModelT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantToggleModel(builder, _o.IsEnabled);
	}
}
