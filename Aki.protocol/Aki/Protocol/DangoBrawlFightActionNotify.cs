using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlFightActionNotify)]
public sealed class DangoBrawlFightActionNotify : IMessage<DangoBrawlFightActionNotify>, IMessage, IEquatable<DangoBrawlFightActionNotify>, IDeepCloneable<DangoBrawlFightActionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionsFieldNumber = 11;

	private static readonly FieldCodec<DangoBrawlFightActionInfo> _repeated_actions_codec = FieldCodec.ForMessage<DangoBrawlFightActionInfo>(90u, DangoBrawlFightActionInfo.Parser);

	private readonly RepeatedField<DangoBrawlFightActionInfo> actions_ = new RepeatedField<DangoBrawlFightActionInfo>();

	public const int IsEndFieldNumber = 12;

	private bool isEnd_;

	public const int PlayerWinFieldNumber = 2;

	private bool playerWin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlFightActionInfo> Actions => actions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnd
	{
		get
		{
			return isEnd_;
		}
		set
		{
			isEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PlayerWin
	{
		get
		{
			return playerWin_;
		}
		set
		{
			playerWin_ = value;
		}
	}

	public static DangoBrawlFightActionNotify Create()
	{
		return new DangoBrawlFightActionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionNotify(DangoBrawlFightActionNotify other)
		: this()
	{
		actions_ = other.actions_.Clone();
		isEnd_ = other.isEnd_;
		playerWin_ = other.playerWin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionNotify Clone()
	{
		return new DangoBrawlFightActionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!actions_.Equals(other.actions_))
		{
			return false;
		}
		if (IsEnd != other.IsEnd)
		{
			return false;
		}
		if (PlayerWin != other.PlayerWin)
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
		num ^= ((object)actions_).GetHashCode();
		if (IsEnd)
		{
			num ^= IsEnd.GetHashCode();
		}
		if (PlayerWin)
		{
			num ^= PlayerWin.GetHashCode();
		}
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
		if (PlayerWin)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(PlayerWin);
		}
		actions_.WriteTo(ref output, _repeated_actions_codec);
		if (IsEnd)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsEnd);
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
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (IsEnd)
		{
			num += 2;
		}
		if (PlayerWin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionNotify other)
	{
		if (other != null)
		{
			actions_.Add((IEnumerable<DangoBrawlFightActionInfo>)other.actions_);
			if (other.IsEnd)
			{
				IsEnd = other.IsEnd;
			}
			if (other.PlayerWin)
			{
				PlayerWin = other.PlayerWin;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 16u:
				PlayerWin = input.ReadBool();
				break;
			case 90u:
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
				break;
			case 96u:
				IsEnd = input.ReadBool();
				break;
			}
		}
	}
}
