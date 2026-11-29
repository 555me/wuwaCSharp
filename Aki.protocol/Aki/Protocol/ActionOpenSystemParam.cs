using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ActionOpenSystemParam : IMessage<ActionOpenSystemParam>, IMessage, IEquatable<ActionOpenSystemParam>, IDeepCloneable<ActionOpenSystemParam>, IBufferMessage
{
	public enum MessageOneofCase
	{
		None = 0,
		OpenSystemBoardData = 3,
		SoaringChallengeData = 4,
		FishingHandInData = 5,
		GreatSwordChallengeData = 6,
		InfrHandInData = 7,
		MotorRaceChallengeData = 8,
		InfrV2HandInData = 9,
		GiantSystemBoardData = 10,
		MechaScoreData = 11
	}

	private UnknownFieldSet _unknownFields;

	public const int ActionOpenTypeFieldNumber = 1;

	private ActionOpenSystemType actionOpenType_;

	public const int IncIdFieldNumber = 2;

	private int incId_;

	public const int OpenSystemBoardDataFieldNumber = 3;

	public const int SoaringChallengeDataFieldNumber = 4;

	public const int FishingHandInDataFieldNumber = 5;

	public const int GreatSwordChallengeDataFieldNumber = 6;

	public const int InfrHandInDataFieldNumber = 7;

	public const int MotorRaceChallengeDataFieldNumber = 8;

	public const int InfrV2HandInDataFieldNumber = 9;

	public const int GiantSystemBoardDataFieldNumber = 10;

	public const int MechaScoreDataFieldNumber = 11;

	private object message_;

	private MessageOneofCase messageCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOpenSystemType ActionOpenType
	{
		get
		{
			return actionOpenType_;
		}
		set
		{
			actionOpenType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenSystemBoardData OpenSystemBoardData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.OpenSystemBoardData)
			{
				return null;
			}
			return (OpenSystemBoardData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.OpenSystemBoardData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SoaringChallengeData SoaringChallengeData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.SoaringChallengeData)
			{
				return null;
			}
			return (SoaringChallengeData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.SoaringChallengeData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingHandInData FishingHandInData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.FishingHandInData)
			{
				return null;
			}
			return (FishingHandInData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.FishingHandInData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GreatSwordChallengeData GreatSwordChallengeData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GreatSwordChallengeData)
			{
				return null;
			}
			return (GreatSwordChallengeData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GreatSwordChallengeData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrHandInData InfrHandInData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.InfrHandInData)
			{
				return null;
			}
			return (InfrHandInData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.InfrHandInData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRaceChallengeData MotorRaceChallengeData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MotorRaceChallengeData)
			{
				return null;
			}
			return (MotorRaceChallengeData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MotorRaceChallengeData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrV2HandInData InfrV2HandInData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.InfrV2HandInData)
			{
				return null;
			}
			return (InfrV2HandInData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.InfrV2HandInData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantSystemBoardData GiantSystemBoardData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.GiantSystemBoardData)
			{
				return null;
			}
			return (GiantSystemBoardData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.GiantSystemBoardData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaScoreData MechaScoreData
	{
		get
		{
			if (messageCase_ != MessageOneofCase.MechaScoreData)
			{
				return null;
			}
			return (MechaScoreData)message_;
		}
		set
		{
			message_ = value;
			messageCase_ = ((value != null) ? MessageOneofCase.MechaScoreData : MessageOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageOneofCase MessageCase => messageCase_;

	public static ActionOpenSystemParam Create()
	{
		return new ActionOpenSystemParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOpenSystemParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOpenSystemParam(ActionOpenSystemParam other)
		: this()
	{
		actionOpenType_ = other.actionOpenType_;
		incId_ = other.incId_;
		switch (other.MessageCase)
		{
		case MessageOneofCase.OpenSystemBoardData:
			OpenSystemBoardData = other.OpenSystemBoardData.Clone();
			break;
		case MessageOneofCase.SoaringChallengeData:
			SoaringChallengeData = other.SoaringChallengeData.Clone();
			break;
		case MessageOneofCase.FishingHandInData:
			FishingHandInData = other.FishingHandInData.Clone();
			break;
		case MessageOneofCase.GreatSwordChallengeData:
			GreatSwordChallengeData = other.GreatSwordChallengeData.Clone();
			break;
		case MessageOneofCase.InfrHandInData:
			InfrHandInData = other.InfrHandInData.Clone();
			break;
		case MessageOneofCase.MotorRaceChallengeData:
			MotorRaceChallengeData = other.MotorRaceChallengeData.Clone();
			break;
		case MessageOneofCase.InfrV2HandInData:
			InfrV2HandInData = other.InfrV2HandInData.Clone();
			break;
		case MessageOneofCase.GiantSystemBoardData:
			GiantSystemBoardData = other.GiantSystemBoardData.Clone();
			break;
		case MessageOneofCase.MechaScoreData:
			MechaScoreData = other.MechaScoreData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionOpenSystemParam Clone()
	{
		return new ActionOpenSystemParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMessage()
	{
		messageCase_ = MessageOneofCase.None;
		message_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActionOpenSystemParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActionOpenSystemParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionOpenType != other.ActionOpenType)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!object.Equals(OpenSystemBoardData, other.OpenSystemBoardData))
		{
			return false;
		}
		if (!object.Equals(SoaringChallengeData, other.SoaringChallengeData))
		{
			return false;
		}
		if (!object.Equals(FishingHandInData, other.FishingHandInData))
		{
			return false;
		}
		if (!object.Equals(GreatSwordChallengeData, other.GreatSwordChallengeData))
		{
			return false;
		}
		if (!object.Equals(InfrHandInData, other.InfrHandInData))
		{
			return false;
		}
		if (!object.Equals(MotorRaceChallengeData, other.MotorRaceChallengeData))
		{
			return false;
		}
		if (!object.Equals(InfrV2HandInData, other.InfrV2HandInData))
		{
			return false;
		}
		if (!object.Equals(GiantSystemBoardData, other.GiantSystemBoardData))
		{
			return false;
		}
		if (!object.Equals(MechaScoreData, other.MechaScoreData))
		{
			return false;
		}
		if (MessageCase != other.MessageCase)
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
		if (ActionOpenType != ActionOpenSystemType.None)
		{
			num ^= ActionOpenType.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.OpenSystemBoardData)
		{
			num ^= OpenSystemBoardData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.SoaringChallengeData)
		{
			num ^= SoaringChallengeData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.FishingHandInData)
		{
			num ^= FishingHandInData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GreatSwordChallengeData)
		{
			num ^= GreatSwordChallengeData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.InfrHandInData)
		{
			num ^= InfrHandInData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MotorRaceChallengeData)
		{
			num ^= MotorRaceChallengeData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.InfrV2HandInData)
		{
			num ^= InfrV2HandInData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.GiantSystemBoardData)
		{
			num ^= GiantSystemBoardData.GetHashCode();
		}
		if (messageCase_ == MessageOneofCase.MechaScoreData)
		{
			num ^= MechaScoreData.GetHashCode();
		}
		num ^= (int)messageCase_;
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
		if (ActionOpenType != ActionOpenSystemType.None)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ActionOpenType);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncId);
		}
		if (messageCase_ == MessageOneofCase.OpenSystemBoardData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)OpenSystemBoardData);
		}
		if (messageCase_ == MessageOneofCase.SoaringChallengeData)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)SoaringChallengeData);
		}
		if (messageCase_ == MessageOneofCase.FishingHandInData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)FishingHandInData);
		}
		if (messageCase_ == MessageOneofCase.GreatSwordChallengeData)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)GreatSwordChallengeData);
		}
		if (messageCase_ == MessageOneofCase.InfrHandInData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)InfrHandInData);
		}
		if (messageCase_ == MessageOneofCase.MotorRaceChallengeData)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)MotorRaceChallengeData);
		}
		if (messageCase_ == MessageOneofCase.InfrV2HandInData)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)InfrV2HandInData);
		}
		if (messageCase_ == MessageOneofCase.GiantSystemBoardData)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)GiantSystemBoardData);
		}
		if (messageCase_ == MessageOneofCase.MechaScoreData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)MechaScoreData);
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
		if (ActionOpenType != ActionOpenSystemType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionOpenType);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (messageCase_ == MessageOneofCase.OpenSystemBoardData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OpenSystemBoardData);
		}
		if (messageCase_ == MessageOneofCase.SoaringChallengeData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SoaringChallengeData);
		}
		if (messageCase_ == MessageOneofCase.FishingHandInData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FishingHandInData);
		}
		if (messageCase_ == MessageOneofCase.GreatSwordChallengeData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GreatSwordChallengeData);
		}
		if (messageCase_ == MessageOneofCase.InfrHandInData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InfrHandInData);
		}
		if (messageCase_ == MessageOneofCase.MotorRaceChallengeData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorRaceChallengeData);
		}
		if (messageCase_ == MessageOneofCase.InfrV2HandInData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InfrV2HandInData);
		}
		if (messageCase_ == MessageOneofCase.GiantSystemBoardData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantSystemBoardData);
		}
		if (messageCase_ == MessageOneofCase.MechaScoreData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MechaScoreData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActionOpenSystemParam other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActionOpenType != ActionOpenSystemType.None)
		{
			ActionOpenType = other.ActionOpenType;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		switch (other.MessageCase)
		{
		case MessageOneofCase.OpenSystemBoardData:
			if (OpenSystemBoardData == null)
			{
				OpenSystemBoardData = new OpenSystemBoardData();
			}
			OpenSystemBoardData.MergeFrom(other.OpenSystemBoardData);
			break;
		case MessageOneofCase.SoaringChallengeData:
			if (SoaringChallengeData == null)
			{
				SoaringChallengeData = new SoaringChallengeData();
			}
			SoaringChallengeData.MergeFrom(other.SoaringChallengeData);
			break;
		case MessageOneofCase.FishingHandInData:
			if (FishingHandInData == null)
			{
				FishingHandInData = new FishingHandInData();
			}
			FishingHandInData.MergeFrom(other.FishingHandInData);
			break;
		case MessageOneofCase.GreatSwordChallengeData:
			if (GreatSwordChallengeData == null)
			{
				GreatSwordChallengeData = new GreatSwordChallengeData();
			}
			GreatSwordChallengeData.MergeFrom(other.GreatSwordChallengeData);
			break;
		case MessageOneofCase.InfrHandInData:
			if (InfrHandInData == null)
			{
				InfrHandInData = new InfrHandInData();
			}
			InfrHandInData.MergeFrom(other.InfrHandInData);
			break;
		case MessageOneofCase.MotorRaceChallengeData:
			if (MotorRaceChallengeData == null)
			{
				MotorRaceChallengeData = new MotorRaceChallengeData();
			}
			MotorRaceChallengeData.MergeFrom(other.MotorRaceChallengeData);
			break;
		case MessageOneofCase.InfrV2HandInData:
			if (InfrV2HandInData == null)
			{
				InfrV2HandInData = new InfrV2HandInData();
			}
			InfrV2HandInData.MergeFrom(other.InfrV2HandInData);
			break;
		case MessageOneofCase.GiantSystemBoardData:
			if (GiantSystemBoardData == null)
			{
				GiantSystemBoardData = new GiantSystemBoardData();
			}
			GiantSystemBoardData.MergeFrom(other.GiantSystemBoardData);
			break;
		case MessageOneofCase.MechaScoreData:
			if (MechaScoreData == null)
			{
				MechaScoreData = new MechaScoreData();
			}
			MechaScoreData.MergeFrom(other.MechaScoreData);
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
			case 8u:
				ActionOpenType = (ActionOpenSystemType)input.ReadEnum();
				break;
			case 16u:
				IncId = input.ReadInt32();
				break;
			case 26u:
			{
				OpenSystemBoardData openSystemBoardData = new OpenSystemBoardData();
				if (messageCase_ == MessageOneofCase.OpenSystemBoardData)
				{
					openSystemBoardData.MergeFrom(OpenSystemBoardData);
				}
				input.ReadMessage((IMessage)(object)openSystemBoardData);
				OpenSystemBoardData = openSystemBoardData;
				break;
			}
			case 34u:
			{
				SoaringChallengeData soaringChallengeData = new SoaringChallengeData();
				if (messageCase_ == MessageOneofCase.SoaringChallengeData)
				{
					soaringChallengeData.MergeFrom(SoaringChallengeData);
				}
				input.ReadMessage((IMessage)(object)soaringChallengeData);
				SoaringChallengeData = soaringChallengeData;
				break;
			}
			case 42u:
			{
				FishingHandInData fishingHandInData = new FishingHandInData();
				if (messageCase_ == MessageOneofCase.FishingHandInData)
				{
					fishingHandInData.MergeFrom(FishingHandInData);
				}
				input.ReadMessage((IMessage)(object)fishingHandInData);
				FishingHandInData = fishingHandInData;
				break;
			}
			case 50u:
			{
				GreatSwordChallengeData greatSwordChallengeData = new GreatSwordChallengeData();
				if (messageCase_ == MessageOneofCase.GreatSwordChallengeData)
				{
					greatSwordChallengeData.MergeFrom(GreatSwordChallengeData);
				}
				input.ReadMessage((IMessage)(object)greatSwordChallengeData);
				GreatSwordChallengeData = greatSwordChallengeData;
				break;
			}
			case 58u:
			{
				InfrHandInData infrHandInData = new InfrHandInData();
				if (messageCase_ == MessageOneofCase.InfrHandInData)
				{
					infrHandInData.MergeFrom(InfrHandInData);
				}
				input.ReadMessage((IMessage)(object)infrHandInData);
				InfrHandInData = infrHandInData;
				break;
			}
			case 66u:
			{
				MotorRaceChallengeData motorRaceChallengeData = new MotorRaceChallengeData();
				if (messageCase_ == MessageOneofCase.MotorRaceChallengeData)
				{
					motorRaceChallengeData.MergeFrom(MotorRaceChallengeData);
				}
				input.ReadMessage((IMessage)(object)motorRaceChallengeData);
				MotorRaceChallengeData = motorRaceChallengeData;
				break;
			}
			case 74u:
			{
				InfrV2HandInData infrV2HandInData = new InfrV2HandInData();
				if (messageCase_ == MessageOneofCase.InfrV2HandInData)
				{
					infrV2HandInData.MergeFrom(InfrV2HandInData);
				}
				input.ReadMessage((IMessage)(object)infrV2HandInData);
				InfrV2HandInData = infrV2HandInData;
				break;
			}
			case 82u:
			{
				GiantSystemBoardData giantSystemBoardData = new GiantSystemBoardData();
				if (messageCase_ == MessageOneofCase.GiantSystemBoardData)
				{
					giantSystemBoardData.MergeFrom(GiantSystemBoardData);
				}
				input.ReadMessage((IMessage)(object)giantSystemBoardData);
				GiantSystemBoardData = giantSystemBoardData;
				break;
			}
			case 90u:
			{
				MechaScoreData mechaScoreData = new MechaScoreData();
				if (messageCase_ == MessageOneofCase.MechaScoreData)
				{
					mechaScoreData.MergeFrom(MechaScoreData);
				}
				input.ReadMessage((IMessage)(object)mechaScoreData);
				MechaScoreData = mechaScoreData;
				break;
			}
			}
		}
	}
}
