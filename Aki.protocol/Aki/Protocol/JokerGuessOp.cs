using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessOp : IMessage<JokerGuessOp>, IMessage, IEquatable<JokerGuessOp>, IDeepCloneable<JokerGuessOp>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		DrawAction = 4,
		PlayAction = 5,
		NewRoundAction = 6,
		SkillTriggerAction = 7,
		SkillExecAction = 8,
		Winner = 9,
		HpRefreshAction = 10,
		DisPlayAction = 11
	}

	private static readonly MessageParser<JokerGuessOp> _parser = new MessageParser<JokerGuessOp>((Func<JokerGuessOp>)(() => new JokerGuessOp()));

	private UnknownFieldSet _unknownFields;

	public const int JokerGuessLevelIdFieldNumber = 1;

	private int jokerGuessLevelId_;

	public const int OpTypeFieldNumber = 2;

	private JokerActionType opType_;

	public const int DrawActionFieldNumber = 4;

	public const int PlayActionFieldNumber = 5;

	public const int NewRoundActionFieldNumber = 6;

	public const int SkillTriggerActionFieldNumber = 7;

	public const int SkillExecActionFieldNumber = 8;

	public const int WinnerFieldNumber = 9;

	public const int HpRefreshActionFieldNumber = 10;

	public const int DisPlayActionFieldNumber = 11;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JokerGuessOp> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JokerGuessLevelId
	{
		get
		{
			return jokerGuessLevelId_;
		}
		set
		{
			jokerGuessLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerActionType OpType
	{
		get
		{
			return opType_;
		}
		set
		{
			opType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDrawCardAction DrawAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.DrawAction)
			{
				return null;
			}
			return (JokerGuessDrawCardAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DrawAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessPlayCardAction PlayAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.PlayAction)
			{
				return null;
			}
			return (JokerGuessPlayCardAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PlayAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessRoundInfo NewRoundAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewRoundAction)
			{
				return null;
			}
			return (JokerGuessRoundInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewRoundAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillTriggerAction SkillTriggerAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.SkillTriggerAction)
			{
				return null;
			}
			return (JokerGuessSkillTriggerAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SkillTriggerAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessSkillExecAction SkillExecAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.SkillExecAction)
			{
				return null;
			}
			return (JokerGuessSkillExecAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SkillExecAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessActor Winner
	{
		get
		{
			if (!HasWinner)
			{
				return JokerGuessActor.Who;
			}
			return (JokerGuessActor)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = DataOneofCase.Winner;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWinner => dataCase_ == DataOneofCase.Winner;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessHpAction HpRefreshAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.HpRefreshAction)
			{
				return null;
			}
			return (JokerGuessHpAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.HpRefreshAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessDisPlayCardAction DisPlayAction
	{
		get
		{
			if (dataCase_ != DataOneofCase.DisPlayAction)
			{
				return null;
			}
			return (JokerGuessDisPlayCardAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DisPlayAction : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static JokerGuessOp Create()
	{
		return new JokerGuessOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessOp(JokerGuessOp other)
		: this()
	{
		jokerGuessLevelId_ = other.jokerGuessLevelId_;
		opType_ = other.opType_;
		switch (other.DataCase)
		{
		case DataOneofCase.DrawAction:
			DrawAction = other.DrawAction.Clone();
			break;
		case DataOneofCase.PlayAction:
			PlayAction = other.PlayAction.Clone();
			break;
		case DataOneofCase.NewRoundAction:
			NewRoundAction = other.NewRoundAction.Clone();
			break;
		case DataOneofCase.SkillTriggerAction:
			SkillTriggerAction = other.SkillTriggerAction.Clone();
			break;
		case DataOneofCase.SkillExecAction:
			SkillExecAction = other.SkillExecAction.Clone();
			break;
		case DataOneofCase.Winner:
			Winner = other.Winner;
			break;
		case DataOneofCase.HpRefreshAction:
			HpRefreshAction = other.HpRefreshAction.Clone();
			break;
		case DataOneofCase.DisPlayAction:
			DisPlayAction = other.DisPlayAction.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessOp Clone()
	{
		return new JokerGuessOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWinner()
	{
		if (HasWinner)
		{
			ClearData();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (JokerGuessLevelId != other.JokerGuessLevelId)
		{
			return false;
		}
		if (OpType != other.OpType)
		{
			return false;
		}
		if (!object.Equals(DrawAction, other.DrawAction))
		{
			return false;
		}
		if (!object.Equals(PlayAction, other.PlayAction))
		{
			return false;
		}
		if (!object.Equals(NewRoundAction, other.NewRoundAction))
		{
			return false;
		}
		if (!object.Equals(SkillTriggerAction, other.SkillTriggerAction))
		{
			return false;
		}
		if (!object.Equals(SkillExecAction, other.SkillExecAction))
		{
			return false;
		}
		if (Winner != other.Winner)
		{
			return false;
		}
		if (!object.Equals(HpRefreshAction, other.HpRefreshAction))
		{
			return false;
		}
		if (!object.Equals(DisPlayAction, other.DisPlayAction))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (JokerGuessLevelId != 0)
		{
			num ^= JokerGuessLevelId.GetHashCode();
		}
		if (OpType != JokerActionType.EnterNewRound)
		{
			num ^= OpType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DrawAction)
		{
			num ^= DrawAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PlayAction)
		{
			num ^= PlayAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewRoundAction)
		{
			num ^= NewRoundAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SkillTriggerAction)
		{
			num ^= SkillTriggerAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SkillExecAction)
		{
			num ^= SkillExecAction.GetHashCode();
		}
		if (HasWinner)
		{
			num ^= Winner.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.HpRefreshAction)
		{
			num ^= HpRefreshAction.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DisPlayAction)
		{
			num ^= DisPlayAction.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (JokerGuessLevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(JokerGuessLevelId);
		}
		if (OpType != JokerActionType.EnterNewRound)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)OpType);
		}
		if (dataCase_ == DataOneofCase.DrawAction)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)DrawAction);
		}
		if (dataCase_ == DataOneofCase.PlayAction)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PlayAction);
		}
		if (dataCase_ == DataOneofCase.NewRoundAction)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)NewRoundAction);
		}
		if (dataCase_ == DataOneofCase.SkillTriggerAction)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)SkillTriggerAction);
		}
		if (dataCase_ == DataOneofCase.SkillExecAction)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SkillExecAction);
		}
		if (HasWinner)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Winner);
		}
		if (dataCase_ == DataOneofCase.HpRefreshAction)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)HpRefreshAction);
		}
		if (dataCase_ == DataOneofCase.DisPlayAction)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)DisPlayAction);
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
		if (JokerGuessLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JokerGuessLevelId);
		}
		if (OpType != JokerActionType.EnterNewRound)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OpType);
		}
		if (dataCase_ == DataOneofCase.DrawAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrawAction);
		}
		if (dataCase_ == DataOneofCase.PlayAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayAction);
		}
		if (dataCase_ == DataOneofCase.NewRoundAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewRoundAction);
		}
		if (dataCase_ == DataOneofCase.SkillTriggerAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillTriggerAction);
		}
		if (dataCase_ == DataOneofCase.SkillExecAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillExecAction);
		}
		if (HasWinner)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Winner);
		}
		if (dataCase_ == DataOneofCase.HpRefreshAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HpRefreshAction);
		}
		if (dataCase_ == DataOneofCase.DisPlayAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DisPlayAction);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.JokerGuessLevelId != 0)
		{
			JokerGuessLevelId = other.JokerGuessLevelId;
		}
		if (other.OpType != JokerActionType.EnterNewRound)
		{
			OpType = other.OpType;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.DrawAction:
			if (DrawAction == null)
			{
				DrawAction = new JokerGuessDrawCardAction();
			}
			DrawAction.MergeFrom(other.DrawAction);
			break;
		case DataOneofCase.PlayAction:
			if (PlayAction == null)
			{
				PlayAction = new JokerGuessPlayCardAction();
			}
			PlayAction.MergeFrom(other.PlayAction);
			break;
		case DataOneofCase.NewRoundAction:
			if (NewRoundAction == null)
			{
				NewRoundAction = new JokerGuessRoundInfo();
			}
			NewRoundAction.MergeFrom(other.NewRoundAction);
			break;
		case DataOneofCase.SkillTriggerAction:
			if (SkillTriggerAction == null)
			{
				SkillTriggerAction = new JokerGuessSkillTriggerAction();
			}
			SkillTriggerAction.MergeFrom(other.SkillTriggerAction);
			break;
		case DataOneofCase.SkillExecAction:
			if (SkillExecAction == null)
			{
				SkillExecAction = new JokerGuessSkillExecAction();
			}
			SkillExecAction.MergeFrom(other.SkillExecAction);
			break;
		case DataOneofCase.Winner:
			Winner = other.Winner;
			break;
		case DataOneofCase.HpRefreshAction:
			if (HpRefreshAction == null)
			{
				HpRefreshAction = new JokerGuessHpAction();
			}
			HpRefreshAction.MergeFrom(other.HpRefreshAction);
			break;
		case DataOneofCase.DisPlayAction:
			if (DisPlayAction == null)
			{
				DisPlayAction = new JokerGuessDisPlayCardAction();
			}
			DisPlayAction.MergeFrom(other.DisPlayAction);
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
				JokerGuessLevelId = input.ReadInt32();
				break;
			case 16u:
				OpType = (JokerActionType)input.ReadEnum();
				break;
			case 34u:
			{
				JokerGuessDrawCardAction jokerGuessDrawCardAction = new JokerGuessDrawCardAction();
				if (dataCase_ == DataOneofCase.DrawAction)
				{
					jokerGuessDrawCardAction.MergeFrom(DrawAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessDrawCardAction);
				DrawAction = jokerGuessDrawCardAction;
				break;
			}
			case 42u:
			{
				JokerGuessPlayCardAction jokerGuessPlayCardAction = new JokerGuessPlayCardAction();
				if (dataCase_ == DataOneofCase.PlayAction)
				{
					jokerGuessPlayCardAction.MergeFrom(PlayAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessPlayCardAction);
				PlayAction = jokerGuessPlayCardAction;
				break;
			}
			case 50u:
			{
				JokerGuessRoundInfo jokerGuessRoundInfo = new JokerGuessRoundInfo();
				if (dataCase_ == DataOneofCase.NewRoundAction)
				{
					jokerGuessRoundInfo.MergeFrom(NewRoundAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessRoundInfo);
				NewRoundAction = jokerGuessRoundInfo;
				break;
			}
			case 58u:
			{
				JokerGuessSkillTriggerAction jokerGuessSkillTriggerAction = new JokerGuessSkillTriggerAction();
				if (dataCase_ == DataOneofCase.SkillTriggerAction)
				{
					jokerGuessSkillTriggerAction.MergeFrom(SkillTriggerAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessSkillTriggerAction);
				SkillTriggerAction = jokerGuessSkillTriggerAction;
				break;
			}
			case 66u:
			{
				JokerGuessSkillExecAction jokerGuessSkillExecAction = new JokerGuessSkillExecAction();
				if (dataCase_ == DataOneofCase.SkillExecAction)
				{
					jokerGuessSkillExecAction.MergeFrom(SkillExecAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessSkillExecAction);
				SkillExecAction = jokerGuessSkillExecAction;
				break;
			}
			case 72u:
				data_ = input.ReadEnum();
				dataCase_ = DataOneofCase.Winner;
				break;
			case 82u:
			{
				JokerGuessHpAction jokerGuessHpAction = new JokerGuessHpAction();
				if (dataCase_ == DataOneofCase.HpRefreshAction)
				{
					jokerGuessHpAction.MergeFrom(HpRefreshAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessHpAction);
				HpRefreshAction = jokerGuessHpAction;
				break;
			}
			case 90u:
			{
				JokerGuessDisPlayCardAction jokerGuessDisPlayCardAction = new JokerGuessDisPlayCardAction();
				if (dataCase_ == DataOneofCase.DisPlayAction)
				{
					jokerGuessDisPlayCardAction.MergeFrom(DisPlayAction);
				}
				input.ReadMessage((IMessage)(object)jokerGuessDisPlayCardAction);
				DisPlayAction = jokerGuessDisPlayCardAction;
				break;
			}
			}
		}
	}
}
