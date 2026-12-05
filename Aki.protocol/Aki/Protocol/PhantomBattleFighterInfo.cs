using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleFighterInfo : IMessage<PhantomBattleFighterInfo>, IMessage, IEquatable<PhantomBattleFighterInfo>, IDeepCloneable<PhantomBattleFighterInfo>, IBufferMessage
{
	public enum PhantomBattleFighterInfoCtxOneofCase
	{
		None = 0,
		PhantomBattleBoardFighterInfoCtx = 2,
		PhantomBattleGamerFighterInfoCtx = 3,
		PhantomBattleCardFighterInfoCtx = 4
	}

	private static readonly MessageParser<PhantomBattleFighterInfo> _parser = new MessageParser<PhantomBattleFighterInfo>((Func<PhantomBattleFighterInfo>)(() => new PhantomBattleFighterInfo()));

	private UnknownFieldSet _unknownFields;

	public const int UIdFieldNumber = 1;

	private int uId_;

	public const int PhantomBattleBoardFighterInfoCtxFieldNumber = 2;

	public const int PhantomBattleGamerFighterInfoCtxFieldNumber = 3;

	public const int PhantomBattleCardFighterInfoCtxFieldNumber = 4;

	private object phantomBattleFighterInfoCtx_;

	private PhantomBattleFighterInfoCtxOneofCase phantomBattleFighterInfoCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleFighterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UId
	{
		get
		{
			return uId_;
		}
		set
		{
			uId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBoardFighterInfoCtx PhantomBattleBoardFighterInfoCtx
	{
		get
		{
			if (phantomBattleFighterInfoCtxCase_ != PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx)
			{
				return null;
			}
			return (PhantomBattleBoardFighterInfoCtx)phantomBattleFighterInfoCtx_;
		}
		set
		{
			phantomBattleFighterInfoCtx_ = value;
			phantomBattleFighterInfoCtxCase_ = ((value != null) ? PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx : PhantomBattleFighterInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFighterInfoCtx PhantomBattleGamerFighterInfoCtx
	{
		get
		{
			if (phantomBattleFighterInfoCtxCase_ != PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx)
			{
				return null;
			}
			return (PhantomBattleGamerFighterInfoCtx)phantomBattleFighterInfoCtx_;
		}
		set
		{
			phantomBattleFighterInfoCtx_ = value;
			phantomBattleFighterInfoCtxCase_ = ((value != null) ? PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx : PhantomBattleFighterInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardFighterInfoCtx PhantomBattleCardFighterInfoCtx
	{
		get
		{
			if (phantomBattleFighterInfoCtxCase_ != PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx)
			{
				return null;
			}
			return (PhantomBattleCardFighterInfoCtx)phantomBattleFighterInfoCtx_;
		}
		set
		{
			phantomBattleFighterInfoCtx_ = value;
			phantomBattleFighterInfoCtxCase_ = ((value != null) ? PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx : PhantomBattleFighterInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfoCtxOneofCase PhantomBattleFighterInfoCtxCase => phantomBattleFighterInfoCtxCase_;

	public static PhantomBattleFighterInfo Create()
	{
		return new PhantomBattleFighterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo(PhantomBattleFighterInfo other)
		: this()
	{
		uId_ = other.uId_;
		switch (other.PhantomBattleFighterInfoCtxCase)
		{
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx:
			PhantomBattleBoardFighterInfoCtx = other.PhantomBattleBoardFighterInfoCtx.Clone();
			break;
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx:
			PhantomBattleGamerFighterInfoCtx = other.PhantomBattleGamerFighterInfoCtx.Clone();
			break;
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx:
			PhantomBattleCardFighterInfoCtx = other.PhantomBattleCardFighterInfoCtx.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo Clone()
	{
		return new PhantomBattleFighterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPhantomBattleFighterInfoCtx()
	{
		phantomBattleFighterInfoCtxCase_ = PhantomBattleFighterInfoCtxOneofCase.None;
		phantomBattleFighterInfoCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleFighterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleFighterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UId != other.UId)
		{
			return false;
		}
		if (!object.Equals(PhantomBattleBoardFighterInfoCtx, other.PhantomBattleBoardFighterInfoCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleGamerFighterInfoCtx, other.PhantomBattleGamerFighterInfoCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleCardFighterInfoCtx, other.PhantomBattleCardFighterInfoCtx))
		{
			return false;
		}
		if (PhantomBattleFighterInfoCtxCase != other.PhantomBattleFighterInfoCtxCase)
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
		if (UId != 0)
		{
			num ^= UId.GetHashCode();
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx)
		{
			num ^= PhantomBattleBoardFighterInfoCtx.GetHashCode();
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx)
		{
			num ^= PhantomBattleGamerFighterInfoCtx.GetHashCode();
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx)
		{
			num ^= PhantomBattleCardFighterInfoCtx.GetHashCode();
		}
		num ^= (int)phantomBattleFighterInfoCtxCase_;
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
		if (UId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(UId);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PhantomBattleBoardFighterInfoCtx);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PhantomBattleGamerFighterInfoCtx);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PhantomBattleCardFighterInfoCtx);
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
		if (UId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UId);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleBoardFighterInfoCtx);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleGamerFighterInfoCtx);
		}
		if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleCardFighterInfoCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleFighterInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UId != 0)
		{
			UId = other.UId;
		}
		switch (other.PhantomBattleFighterInfoCtxCase)
		{
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx:
			if (PhantomBattleBoardFighterInfoCtx == null)
			{
				PhantomBattleBoardFighterInfoCtx = new PhantomBattleBoardFighterInfoCtx();
			}
			PhantomBattleBoardFighterInfoCtx.MergeFrom(other.PhantomBattleBoardFighterInfoCtx);
			break;
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx:
			if (PhantomBattleGamerFighterInfoCtx == null)
			{
				PhantomBattleGamerFighterInfoCtx = new PhantomBattleGamerFighterInfoCtx();
			}
			PhantomBattleGamerFighterInfoCtx.MergeFrom(other.PhantomBattleGamerFighterInfoCtx);
			break;
		case PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx:
			if (PhantomBattleCardFighterInfoCtx == null)
			{
				PhantomBattleCardFighterInfoCtx = new PhantomBattleCardFighterInfoCtx();
			}
			PhantomBattleCardFighterInfoCtx.MergeFrom(other.PhantomBattleCardFighterInfoCtx);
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
				UId = input.ReadInt32();
				break;
			case 18u:
			{
				PhantomBattleBoardFighterInfoCtx phantomBattleBoardFighterInfoCtx = new PhantomBattleBoardFighterInfoCtx();
				if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleBoardFighterInfoCtx)
				{
					phantomBattleBoardFighterInfoCtx.MergeFrom(PhantomBattleBoardFighterInfoCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleBoardFighterInfoCtx);
				PhantomBattleBoardFighterInfoCtx = phantomBattleBoardFighterInfoCtx;
				break;
			}
			case 26u:
			{
				PhantomBattleGamerFighterInfoCtx phantomBattleGamerFighterInfoCtx = new PhantomBattleGamerFighterInfoCtx();
				if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleGamerFighterInfoCtx)
				{
					phantomBattleGamerFighterInfoCtx.MergeFrom(PhantomBattleGamerFighterInfoCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleGamerFighterInfoCtx);
				PhantomBattleGamerFighterInfoCtx = phantomBattleGamerFighterInfoCtx;
				break;
			}
			case 34u:
			{
				PhantomBattleCardFighterInfoCtx phantomBattleCardFighterInfoCtx = new PhantomBattleCardFighterInfoCtx();
				if (phantomBattleFighterInfoCtxCase_ == PhantomBattleFighterInfoCtxOneofCase.PhantomBattleCardFighterInfoCtx)
				{
					phantomBattleCardFighterInfoCtx.MergeFrom(PhantomBattleCardFighterInfoCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleCardFighterInfoCtx);
				PhantomBattleCardFighterInfoCtx = phantomBattleCardFighterInfoCtx;
				break;
			}
			}
		}
	}
}
