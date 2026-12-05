using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryEvacuateConfirmBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractionConfirmBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return (EInteractionConfirmBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryEvacuateConfirmBox GetRootAsIHonamiStoryEvacuateConfirmBox(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryEvacuateConfirmBox(_bb, default);
	}

	public static IHonamiStoryEvacuateConfirmBox GetRootAsIHonamiStoryEvacuateConfirmBox(ByteBuffer _bb, IHonamiStoryEvacuateConfirmBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryEvacuateConfirmBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHonamiStoryEvacuateConfirmBox> CreateIHonamiStoryEvacuateConfirmBox(FlatBufferBuilder builder, EInteractionConfirmBoxType Type = EInteractionConfirmBoxType.Common)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHonamiStoryEvacuateConfirmBox(builder);
	}

	public static void StartIHonamiStoryEvacuateConfirmBox(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractionConfirmBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHonamiStoryEvacuateConfirmBox> EndIHonamiStoryEvacuateConfirmBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryEvacuateConfirmBox>(builder.EndTable());
	}

	public IHonamiStoryEvacuateConfirmBoxT UnPack()
	{
		IHonamiStoryEvacuateConfirmBoxT honamiStoryEvacuateConfirmBoxT = new IHonamiStoryEvacuateConfirmBoxT();
		UnPackTo(honamiStoryEvacuateConfirmBoxT);
		return honamiStoryEvacuateConfirmBoxT;
	}

	public void UnPackTo(IHonamiStoryEvacuateConfirmBoxT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHonamiStoryEvacuateConfirmBox> Pack(FlatBufferBuilder builder, IHonamiStoryEvacuateConfirmBoxT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHonamiStoryEvacuateConfirmBox(builder, _o.Type);
	}
}
