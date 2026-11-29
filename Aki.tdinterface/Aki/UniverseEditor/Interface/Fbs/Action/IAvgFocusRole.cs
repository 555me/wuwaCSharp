using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgFocusRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsFocus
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

	public static IAvgFocusRole GetRootAsIAvgFocusRole(ByteBuffer _bb)
	{
		return GetRootAsIAvgFocusRole(_bb, default);
	}

	public static IAvgFocusRole GetRootAsIAvgFocusRole(ByteBuffer _bb, IAvgFocusRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgFocusRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAvgFocusRole> CreateIAvgFocusRole(FlatBufferBuilder builder, bool IsFocus = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsFocus(builder, IsFocus);
		return EndIAvgFocusRole(builder);
	}

	public static void StartIAvgFocusRole(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsFocus(FlatBufferBuilder builder, bool isFocus)
	{
		builder.AddBool(0, isFocus, false);
	}

	public static Offset<IAvgFocusRole> EndIAvgFocusRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgFocusRole>(builder.EndTable());
	}

	public IAvgFocusRoleT UnPack()
	{
		IAvgFocusRoleT avgFocusRoleT = new IAvgFocusRoleT();
		UnPackTo(avgFocusRoleT);
		return avgFocusRoleT;
	}

	public void UnPackTo(IAvgFocusRoleT _o)
	{
		_o.IsFocus = IsFocus;
	}

	public static Offset<IAvgFocusRole> Pack(FlatBufferBuilder builder, IAvgFocusRoleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAvgFocusRole(builder, _o.IsFocus);
	}
}
