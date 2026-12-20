using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerStepUpdateNotify)]
public sealed class RoleTowerStepUpdateNotify : IMessage<RoleTowerStepUpdateNotify>, IMessage, IEquatable<RoleTowerStepUpdateNotify>, IDeepCloneable<RoleTowerStepUpdateNotify>, IBufferMessage
{
	public enum StepPbDataOneofCase
	{
		None = 0,
		PrepareStepPbData = 2,
		BattleStepPbData = 4,
		SettleStepPbData = 15,
		TeamUpgradeStepPbData = 7,
		LoadSubLevelStepPbData = 10
	}

	private UnknownFieldSet _unknownFields;

	public const int NeedOpenUiFieldNumber = 9;

	private bool needOpenUi_;

	public const int PrepareStepPbDataFieldNumber = 2;

	public const int BattleStepPbDataFieldNumber = 4;

	public const int SettleStepPbDataFieldNumber = 15;

	public const int TeamUpgradeStepPbDataFieldNumber = 7;

	public const int LoadSubLevelStepPbDataFieldNumber = 10;

	private object stepPbData_;

	private StepPbDataOneofCase stepPbDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedOpenUi
	{
		get
		{
			return needOpenUi_;
		}
		set
		{
			needOpenUi_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareStepPbData PrepareStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.PrepareStepPbData)
			{
				return null;
			}
			return (RoleTowerPrepareStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.PrepareStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBattleStepPbData BattleStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.BattleStepPbData)
			{
				return null;
			}
			return (RoleTowerBattleStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.BattleStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerSettleStepPbData SettleStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.SettleStepPbData)
			{
				return null;
			}
			return (RoleTowerSettleStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.SettleStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTeamUpgradeStepPbData TeamUpgradeStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.TeamUpgradeStepPbData)
			{
				return null;
			}
			return (RoleTowerTeamUpgradeStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.TeamUpgradeStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerLoadSubLevelStepPbData LoadSubLevelStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.LoadSubLevelStepPbData)
			{
				return null;
			}
			return (RoleTowerLoadSubLevelStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.LoadSubLevelStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StepPbDataOneofCase StepPbDataCase => stepPbDataCase_;

	public static RoleTowerStepUpdateNotify Create()
	{
		return new RoleTowerStepUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStepUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStepUpdateNotify(RoleTowerStepUpdateNotify other)
		: this()
	{
		needOpenUi_ = other.needOpenUi_;
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.PrepareStepPbData:
			PrepareStepPbData = other.PrepareStepPbData.Clone();
			break;
		case StepPbDataOneofCase.BattleStepPbData:
			BattleStepPbData = other.BattleStepPbData.Clone();
			break;
		case StepPbDataOneofCase.SettleStepPbData:
			SettleStepPbData = other.SettleStepPbData.Clone();
			break;
		case StepPbDataOneofCase.TeamUpgradeStepPbData:
			TeamUpgradeStepPbData = other.TeamUpgradeStepPbData.Clone();
			break;
		case StepPbDataOneofCase.LoadSubLevelStepPbData:
			LoadSubLevelStepPbData = other.LoadSubLevelStepPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStepUpdateNotify Clone()
	{
		return new RoleTowerStepUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStepPbData()
	{
		stepPbDataCase_ = StepPbDataOneofCase.None;
		stepPbData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerStepUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerStepUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NeedOpenUi != other.NeedOpenUi)
		{
			return false;
		}
		if (!object.Equals(PrepareStepPbData, other.PrepareStepPbData))
		{
			return false;
		}
		if (!object.Equals(BattleStepPbData, other.BattleStepPbData))
		{
			return false;
		}
		if (!object.Equals(SettleStepPbData, other.SettleStepPbData))
		{
			return false;
		}
		if (!object.Equals(TeamUpgradeStepPbData, other.TeamUpgradeStepPbData))
		{
			return false;
		}
		if (!object.Equals(LoadSubLevelStepPbData, other.LoadSubLevelStepPbData))
		{
			return false;
		}
		if (StepPbDataCase != other.StepPbDataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NeedOpenUi)
		{
			num ^= NeedOpenUi.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num ^= PrepareStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.BattleStepPbData)
		{
			num ^= BattleStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.SettleStepPbData)
		{
			num ^= SettleStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.TeamUpgradeStepPbData)
		{
			num ^= TeamUpgradeStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.LoadSubLevelStepPbData)
		{
			num ^= LoadSubLevelStepPbData.GetHashCode();
		}
		num ^= (int)stepPbDataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PrepareStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.BattleStepPbData)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)BattleStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.TeamUpgradeStepPbData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)TeamUpgradeStepPbData);
		}
		if (NeedOpenUi)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(NeedOpenUi);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.LoadSubLevelStepPbData)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)LoadSubLevelStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.SettleStepPbData)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)SettleStepPbData);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NeedOpenUi)
		{
			num += 2;
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PrepareStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.BattleStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BattleStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.SettleStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SettleStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.TeamUpgradeStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TeamUpgradeStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.LoadSubLevelStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LoadSubLevelStepPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerStepUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.NeedOpenUi)
		{
			NeedOpenUi = other.NeedOpenUi;
		}
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.PrepareStepPbData:
			if (PrepareStepPbData == null)
			{
				PrepareStepPbData = new RoleTowerPrepareStepPbData();
			}
			PrepareStepPbData.MergeFrom(other.PrepareStepPbData);
			break;
		case StepPbDataOneofCase.BattleStepPbData:
			if (BattleStepPbData == null)
			{
				BattleStepPbData = new RoleTowerBattleStepPbData();
			}
			BattleStepPbData.MergeFrom(other.BattleStepPbData);
			break;
		case StepPbDataOneofCase.SettleStepPbData:
			if (SettleStepPbData == null)
			{
				SettleStepPbData = new RoleTowerSettleStepPbData();
			}
			SettleStepPbData.MergeFrom(other.SettleStepPbData);
			break;
		case StepPbDataOneofCase.TeamUpgradeStepPbData:
			if (TeamUpgradeStepPbData == null)
			{
				TeamUpgradeStepPbData = new RoleTowerTeamUpgradeStepPbData();
			}
			TeamUpgradeStepPbData.MergeFrom(other.TeamUpgradeStepPbData);
			break;
		case StepPbDataOneofCase.LoadSubLevelStepPbData:
			if (LoadSubLevelStepPbData == null)
			{
				LoadSubLevelStepPbData = new RoleTowerLoadSubLevelStepPbData();
			}
			LoadSubLevelStepPbData.MergeFrom(other.LoadSubLevelStepPbData);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 18u:
			{
				RoleTowerPrepareStepPbData roleTowerPrepareStepPbData = new RoleTowerPrepareStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
				{
					roleTowerPrepareStepPbData.MergeFrom(PrepareStepPbData);
				}
				input.ReadMessage((IMessage)(object)roleTowerPrepareStepPbData);
				PrepareStepPbData = roleTowerPrepareStepPbData;
				break;
			}
			case 34u:
			{
				RoleTowerBattleStepPbData roleTowerBattleStepPbData = new RoleTowerBattleStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.BattleStepPbData)
				{
					roleTowerBattleStepPbData.MergeFrom(BattleStepPbData);
				}
				input.ReadMessage((IMessage)(object)roleTowerBattleStepPbData);
				BattleStepPbData = roleTowerBattleStepPbData;
				break;
			}
			case 58u:
			{
				RoleTowerTeamUpgradeStepPbData roleTowerTeamUpgradeStepPbData = new RoleTowerTeamUpgradeStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.TeamUpgradeStepPbData)
				{
					roleTowerTeamUpgradeStepPbData.MergeFrom(TeamUpgradeStepPbData);
				}
				input.ReadMessage((IMessage)(object)roleTowerTeamUpgradeStepPbData);
				TeamUpgradeStepPbData = roleTowerTeamUpgradeStepPbData;
				break;
			}
			case 72u:
				NeedOpenUi = input.ReadBool();
				break;
			case 82u:
			{
				RoleTowerLoadSubLevelStepPbData roleTowerLoadSubLevelStepPbData = new RoleTowerLoadSubLevelStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.LoadSubLevelStepPbData)
				{
					roleTowerLoadSubLevelStepPbData.MergeFrom(LoadSubLevelStepPbData);
				}
				input.ReadMessage((IMessage)(object)roleTowerLoadSubLevelStepPbData);
				LoadSubLevelStepPbData = roleTowerLoadSubLevelStepPbData;
				break;
			}
			case 122u:
			{
				RoleTowerSettleStepPbData roleTowerSettleStepPbData = new RoleTowerSettleStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.SettleStepPbData)
				{
					roleTowerSettleStepPbData.MergeFrom(SettleStepPbData);
				}
				input.ReadMessage((IMessage)(object)roleTowerSettleStepPbData);
				SettleStepPbData = roleTowerSettleStepPbData;
				break;
			}
			}
		}
	}
}
