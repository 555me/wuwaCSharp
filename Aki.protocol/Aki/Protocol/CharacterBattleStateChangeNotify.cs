using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CharacterBattleStateChangeNotify)]
public sealed class CharacterBattleStateChangeNotify : IMessage<CharacterBattleStateChangeNotify>, IMessage, IEquatable<CharacterBattleStateChangeNotify>, IDeepCloneable<CharacterBattleStateChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CharacterBattleStateInfoFieldNumber = 10;

	private static readonly FieldCodec<CharacterBattleStateInfo> _repeated_characterBattleStateInfo_codec = FieldCodec.ForMessage<CharacterBattleStateInfo>(82u, Aki.Protocol.CharacterBattleStateInfo.Parser);

	private readonly RepeatedField<CharacterBattleStateInfo> characterBattleStateInfo_ = new RepeatedField<CharacterBattleStateInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CharacterBattleStateInfo> CharacterBattleStateInfo => characterBattleStateInfo_;

	public static CharacterBattleStateChangeNotify Create()
	{
		return new CharacterBattleStateChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateChangeNotify(CharacterBattleStateChangeNotify other)
		: this()
	{
		characterBattleStateInfo_ = other.characterBattleStateInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateChangeNotify Clone()
	{
		return new CharacterBattleStateChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterBattleStateChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterBattleStateChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!characterBattleStateInfo_.Equals(other.characterBattleStateInfo_))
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
		num ^= ((object)characterBattleStateInfo_).GetHashCode();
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
		characterBattleStateInfo_.WriteTo(ref output, _repeated_characterBattleStateInfo_codec);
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
		num += characterBattleStateInfo_.CalculateSize(_repeated_characterBattleStateInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterBattleStateChangeNotify other)
	{
		if (other != null)
		{
			characterBattleStateInfo_.Add((IEnumerable<CharacterBattleStateInfo>)other.characterBattleStateInfo_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				characterBattleStateInfo_.AddEntriesFrom(ref input, _repeated_characterBattleStateInfo_codec);
			}
		}
	}
}
