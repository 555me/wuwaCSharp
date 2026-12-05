using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISheriffUnlockProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ProgressId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISheriffUnlockProgress GetRootAsISheriffUnlockProgress(ByteBuffer _bb)
	{
		return GetRootAsISheriffUnlockProgress(_bb, default);
	}

	public static ISheriffUnlockProgress GetRootAsISheriffUnlockProgress(ByteBuffer _bb, ISheriffUnlockProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISheriffUnlockProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISheriffUnlockProgress> CreateISheriffUnlockProgress(FlatBufferBuilder builder, int ProgressId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddProgressId(builder, ProgressId);
		return EndISheriffUnlockProgress(builder);
	}

	public static void StartISheriffUnlockProgress(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddProgressId(FlatBufferBuilder builder, int progressId)
	{
		builder.AddInt(0, progressId, 0);
	}

	public static Offset<ISheriffUnlockProgress> EndISheriffUnlockProgress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISheriffUnlockProgress>(builder.EndTable());
	}

	public ISheriffUnlockProgressT UnPack()
	{
		ISheriffUnlockProgressT sheriffUnlockProgressT = new ISheriffUnlockProgressT();
		UnPackTo(sheriffUnlockProgressT);
		return sheriffUnlockProgressT;
	}

	public void UnPackTo(ISheriffUnlockProgressT _o)
	{
		_o.ProgressId = ProgressId;
	}

	public static Offset<ISheriffUnlockProgress> Pack(FlatBufferBuilder builder, ISheriffUnlockProgressT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISheriffUnlockProgress(builder, _o.ProgressId);
	}
}
