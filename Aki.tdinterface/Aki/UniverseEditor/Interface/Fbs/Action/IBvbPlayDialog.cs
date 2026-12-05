using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbPlayDialog : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbPlayDialogType DialogType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbPlayDialogType.DungeonBegin;
			}
			return (EBvbPlayDialogType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbPlayDialog GetRootAsIBvbPlayDialog(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayDialog(_bb, default);
	}

	public static IBvbPlayDialog GetRootAsIBvbPlayDialog(ByteBuffer _bb, IBvbPlayDialog obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayDialog __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbPlayDialog> CreateIBvbPlayDialog(FlatBufferBuilder builder, EBvbPlayDialogType DialogType = EBvbPlayDialogType.DungeonBegin)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddDialogType(builder, DialogType);
		return EndIBvbPlayDialog(builder);
	}

	public static void StartIBvbPlayDialog(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddDialogType(FlatBufferBuilder builder, EBvbPlayDialogType dialogType)
	{
		builder.AddByte(0, (byte)dialogType, (byte)0);
	}

	public static Offset<IBvbPlayDialog> EndIBvbPlayDialog(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayDialog>(builder.EndTable());
	}

	public IBvbPlayDialogT UnPack()
	{
		IBvbPlayDialogT bvbPlayDialogT = new IBvbPlayDialogT();
		UnPackTo(bvbPlayDialogT);
		return bvbPlayDialogT;
	}

	public void UnPackTo(IBvbPlayDialogT _o)
	{
		_o.DialogType = DialogType;
	}

	public static Offset<IBvbPlayDialog> Pack(FlatBufferBuilder builder, IBvbPlayDialogT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbPlayDialog(builder, _o.DialogType);
	}
}
