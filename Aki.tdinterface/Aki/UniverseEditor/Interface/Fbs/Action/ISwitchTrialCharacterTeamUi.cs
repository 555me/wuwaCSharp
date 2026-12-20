using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchTrialCharacterTeamUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrialCharacterTeamUiOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrialCharacterTeamUiOperation.Switch;
			}
			return (ETrialCharacterTeamUiOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TeamUiListLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static ISwitchTrialCharacterTeamUi GetRootAsISwitchTrialCharacterTeamUi(ByteBuffer _bb)
	{
		return GetRootAsISwitchTrialCharacterTeamUi(_bb, default);
	}

	public static ISwitchTrialCharacterTeamUi GetRootAsISwitchTrialCharacterTeamUi(ByteBuffer _bb, ISwitchTrialCharacterTeamUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchTrialCharacterTeamUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISwitchTrialCharacterTeamUiEntry? TeamUiList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISwitchTrialCharacterTeamUiEntry).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
