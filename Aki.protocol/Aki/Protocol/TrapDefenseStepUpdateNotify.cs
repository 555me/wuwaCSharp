using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseStepUpdateNotify)]
public sealed class TrapDefenseStepUpdateNotify : IMessage<TrapDefenseStepUpdateNotify>, IMessage, IEquatable<TrapDefenseStepUpdateNotify>, IDeepCloneable<TrapDefenseStepUpdateNotify>, IBufferMessage
{
	public enum StepPbDataOneofCase
	{
		None = 0,
		MapChangeStepPbData = 5,
		PreviewStepPbData = 3,
		MonsterStepPbData = 15,
		RewardStepPbData = 14
	}

	private UnknownFieldSet _unknownFields;

	public const int MapChangeStepPbDataFieldNumber = 5;

	public const int PreviewStepPbDataFieldNumber = 3;

	public const int MonsterStepPbDataFieldNumber = 15;

	public const int RewardStepPbDataFieldNumber = 14;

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
	public TrapDefenseMapChangeStepPbData MapChangeStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.MapChangeStepPbData)
			{
				return null;
			}
			return (TrapDefenseMapChangeStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.MapChangeStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefensePreviewStepPbData PreviewStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.PreviewStepPbData)
			{
				return null;
			}
			return (TrapDefensePreviewStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.PreviewStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterStepPbData MonsterStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.MonsterStepPbData)
			{
				return null;
			}
			return (TrapDefenseSpawnMonsterStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.MonsterStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseRewardStepPbData RewardStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.RewardStepPbData)
			{
				return null;
			}
			return (TrapDefenseRewardStepPbData)stepPbData_;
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

	public static TrapDefenseStepUpdateNotify Create()
	{
		return new TrapDefenseStepUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseStepUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseStepUpdateNotify(TrapDefenseStepUpdateNotify other)
		: this()
	{
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.MapChangeStepPbData:
			MapChangeStepPbData = other.MapChangeStepPbData.Clone();
			break;
		case StepPbDataOneofCase.PreviewStepPbData:
			PreviewStepPbData = other.PreviewStepPbData.Clone();
			break;
		case StepPbDataOneofCase.MonsterStepPbData:
			MonsterStepPbData = other.MonsterStepPbData.Clone();
			break;
		case StepPbDataOneofCase.RewardStepPbData:
			RewardStepPbData = other.RewardStepPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseStepUpdateNotify Clone()
	{
		return new TrapDefenseStepUpdateNotify(this);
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
		return Equals(other as TrapDefenseStepUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseStepUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MapChangeStepPbData, other.MapChangeStepPbData))
		{
			return false;
		}
		if (!object.Equals(PreviewStepPbData, other.PreviewStepPbData))
		{
			return false;
		}
		if (!object.Equals(MonsterStepPbData, other.MonsterStepPbData))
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
		if (stepPbDataCase_ == StepPbDataOneofCase.MapChangeStepPbData)
		{
			num ^= MapChangeStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PreviewStepPbData)
		{
			num ^= PreviewStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.MonsterStepPbData)
		{
			num ^= MonsterStepPbData.GetHashCode();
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
		if (stepPbDataCase_ == StepPbDataOneofCase.PreviewStepPbData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PreviewStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.MapChangeStepPbData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)MapChangeStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)RewardStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.MonsterStepPbData)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)MonsterStepPbData);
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
		if (stepPbDataCase_ == StepPbDataOneofCase.MapChangeStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapChangeStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PreviewStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreviewStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.MonsterStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterStepPbData);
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
	public void MergeFrom(TrapDefenseStepUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.MapChangeStepPbData:
			if (MapChangeStepPbData == null)
			{
				MapChangeStepPbData = new TrapDefenseMapChangeStepPbData();
			}
			MapChangeStepPbData.MergeFrom(other.MapChangeStepPbData);
			break;
		case StepPbDataOneofCase.PreviewStepPbData:
			if (PreviewStepPbData == null)
			{
				PreviewStepPbData = new TrapDefensePreviewStepPbData();
			}
			PreviewStepPbData.MergeFrom(other.PreviewStepPbData);
			break;
		case StepPbDataOneofCase.MonsterStepPbData:
			if (MonsterStepPbData == null)
			{
				MonsterStepPbData = new TrapDefenseSpawnMonsterStepPbData();
			}
			MonsterStepPbData.MergeFrom(other.MonsterStepPbData);
			break;
		case StepPbDataOneofCase.RewardStepPbData:
			if (RewardStepPbData == null)
			{
				RewardStepPbData = new TrapDefenseRewardStepPbData();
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
			case 26u:
			{
				TrapDefensePreviewStepPbData trapDefensePreviewStepPbData = new TrapDefensePreviewStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.PreviewStepPbData)
				{
					trapDefensePreviewStepPbData.MergeFrom(PreviewStepPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefensePreviewStepPbData);
				PreviewStepPbData = trapDefensePreviewStepPbData;
				break;
			}
			case 42u:
			{
				TrapDefenseMapChangeStepPbData trapDefenseMapChangeStepPbData = new TrapDefenseMapChangeStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.MapChangeStepPbData)
				{
					trapDefenseMapChangeStepPbData.MergeFrom(MapChangeStepPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseMapChangeStepPbData);
				MapChangeStepPbData = trapDefenseMapChangeStepPbData;
				break;
			}
			case 114u:
			{
				TrapDefenseRewardStepPbData trapDefenseRewardStepPbData = new TrapDefenseRewardStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.RewardStepPbData)
				{
					trapDefenseRewardStepPbData.MergeFrom(RewardStepPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseRewardStepPbData);
				RewardStepPbData = trapDefenseRewardStepPbData;
				break;
			}
			case 122u:
			{
				TrapDefenseSpawnMonsterStepPbData trapDefenseSpawnMonsterStepPbData = new TrapDefenseSpawnMonsterStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.MonsterStepPbData)
				{
					trapDefenseSpawnMonsterStepPbData.MergeFrom(MonsterStepPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseSpawnMonsterStepPbData);
				MonsterStepPbData = trapDefenseSpawnMonsterStepPbData;
				break;
			}
			}
		}
	}
}
