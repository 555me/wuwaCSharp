using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsStepAdvanceRequest)]
public sealed class SurvivorsStepAdvanceRequest : IMessage<SurvivorsStepAdvanceRequest>, IMessage, IEquatable<SurvivorsStepAdvanceRequest>, IDeepCloneable<SurvivorsStepAdvanceRequest>, IBufferMessage
{
	public enum StepPbDataOneofCase
	{
		None = 0,
		PrepareStepPbData = 2,
		CombatStepPbData = 10,
		EndStepPbData = 11,
		RewardStepPbData = 15
	}

	private UnknownFieldSet _unknownFields;

	public const int PrepareStepPbDataFieldNumber = 2;

	public const int CombatStepPbDataFieldNumber = 10;

	public const int EndStepPbDataFieldNumber = 11;

	public const int RewardStepPbDataFieldNumber = 15;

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
	public SurvivorsPrepareStepPbData PrepareStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.PrepareStepPbData)
			{
				return null;
			}
			return (SurvivorsPrepareStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.PrepareStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsCombatStepPbData CombatStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.CombatStepPbData)
			{
				return null;
			}
			return (SurvivorsCombatStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.CombatStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsEndStepPbData EndStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.EndStepPbData)
			{
				return null;
			}
			return (SurvivorsEndStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.EndStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsRewardStepPbData RewardStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.RewardStepPbData)
			{
				return null;
			}
			return (SurvivorsRewardStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.RewardStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StepPbDataOneofCase StepPbDataCase => stepPbDataCase_;

	public static SurvivorsStepAdvanceRequest Create()
	{
		return new SurvivorsStepAdvanceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsStepAdvanceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsStepAdvanceRequest(SurvivorsStepAdvanceRequest other)
		: this()
	{
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.PrepareStepPbData:
			PrepareStepPbData = other.PrepareStepPbData.Clone();
			break;
		case StepPbDataOneofCase.CombatStepPbData:
			CombatStepPbData = other.CombatStepPbData.Clone();
			break;
		case StepPbDataOneofCase.EndStepPbData:
			EndStepPbData = other.EndStepPbData.Clone();
			break;
		case StepPbDataOneofCase.RewardStepPbData:
			RewardStepPbData = other.RewardStepPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsStepAdvanceRequest Clone()
	{
		return new SurvivorsStepAdvanceRequest(this);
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
		return Equals(other as SurvivorsStepAdvanceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsStepAdvanceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PrepareStepPbData, other.PrepareStepPbData))
		{
			return false;
		}
		if (!object.Equals(CombatStepPbData, other.CombatStepPbData))
		{
			return false;
		}
		if (!object.Equals(EndStepPbData, other.EndStepPbData))
		{
			return false;
		}
		if (!object.Equals(RewardStepPbData, other.RewardStepPbData))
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
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num ^= PrepareStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			num ^= CombatStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num ^= EndStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
		{
			num ^= RewardStepPbData.GetHashCode();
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
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)CombatStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)EndStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)RewardStepPbData);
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
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PrepareStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RewardStepPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsStepAdvanceRequest other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.PrepareStepPbData:
			if (PrepareStepPbData == null)
			{
				PrepareStepPbData = new SurvivorsPrepareStepPbData();
			}
			PrepareStepPbData.MergeFrom(other.PrepareStepPbData);
			break;
		case StepPbDataOneofCase.CombatStepPbData:
			if (CombatStepPbData == null)
			{
				CombatStepPbData = new SurvivorsCombatStepPbData();
			}
			CombatStepPbData.MergeFrom(other.CombatStepPbData);
			break;
		case StepPbDataOneofCase.EndStepPbData:
			if (EndStepPbData == null)
			{
				EndStepPbData = new SurvivorsEndStepPbData();
			}
			EndStepPbData.MergeFrom(other.EndStepPbData);
			break;
		case StepPbDataOneofCase.RewardStepPbData:
			if (RewardStepPbData == null)
			{
				RewardStepPbData = new SurvivorsRewardStepPbData();
			}
			RewardStepPbData.MergeFrom(other.RewardStepPbData);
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
				SurvivorsPrepareStepPbData survivorsPrepareStepPbData = new SurvivorsPrepareStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
				{
					survivorsPrepareStepPbData.MergeFrom(PrepareStepPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsPrepareStepPbData);
				PrepareStepPbData = survivorsPrepareStepPbData;
				break;
			}
			case 82u:
			{
				SurvivorsCombatStepPbData survivorsCombatStepPbData = new SurvivorsCombatStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
				{
					survivorsCombatStepPbData.MergeFrom(CombatStepPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsCombatStepPbData);
				CombatStepPbData = survivorsCombatStepPbData;
				break;
			}
			case 90u:
			{
				SurvivorsEndStepPbData survivorsEndStepPbData = new SurvivorsEndStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
				{
					survivorsEndStepPbData.MergeFrom(EndStepPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsEndStepPbData);
				EndStepPbData = survivorsEndStepPbData;
				break;
			}
			case 122u:
			{
				SurvivorsRewardStepPbData survivorsRewardStepPbData = new SurvivorsRewardStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
				{
					survivorsRewardStepPbData.MergeFrom(RewardStepPbData);
				}
				input.ReadMessage((IMessage)(object)survivorsRewardStepPbData);
				RewardStepPbData = survivorsRewardStepPbData;
				break;
			}
			}
		}
	}
}
