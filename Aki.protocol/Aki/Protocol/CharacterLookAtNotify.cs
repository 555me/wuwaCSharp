using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CharacterLookAtNotify)]
public sealed class CharacterLookAtNotify : IMessage<CharacterLookAtNotify>, IMessage, IEquatable<CharacterLookAtNotify>, IDeepCloneable<CharacterLookAtNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreeOwnerIdFieldNumber = 13;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 15;

	private long treeIncId_;

	public const int CharacterLookAtInfosFieldNumber = 10;

	private static readonly FieldCodec<CharacterLookAtInfo> _repeated_characterLookAtInfos_codec = FieldCodec.ForMessage<CharacterLookAtInfo>(82u, CharacterLookAtInfo.Parser);

	private readonly RepeatedField<CharacterLookAtInfo> characterLookAtInfos_ = new RepeatedField<CharacterLookAtInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CharacterLookAtInfo> CharacterLookAtInfos => characterLookAtInfos_;

	public static CharacterLookAtNotify Create()
	{
		return new CharacterLookAtNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtNotify(CharacterLookAtNotify other)
		: this()
	{
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		characterLookAtInfos_ = other.characterLookAtInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterLookAtNotify Clone()
	{
		return new CharacterLookAtNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterLookAtNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterLookAtNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (!characterLookAtInfos_.Equals(other.characterLookAtInfos_))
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		num ^= ((object)characterLookAtInfos_).GetHashCode();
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
		characterLookAtInfos_.WriteTo(ref output, _repeated_characterLookAtInfos_codec);
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(TreeIncId);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		num += characterLookAtInfos_.CalculateSize(_repeated_characterLookAtInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterLookAtNotify other)
	{
		if (other != null)
		{
			if (other.TreeOwnerId != 0)
			{
				TreeOwnerId = other.TreeOwnerId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			characterLookAtInfos_.Add((IEnumerable<CharacterLookAtInfo>)other.characterLookAtInfos_);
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
			case 82u:
				characterLookAtInfos_.AddEntriesFrom(ref input, _repeated_characterLookAtInfos_codec);
				break;
			case 104u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 120u:
				TreeIncId = input.ReadInt64();
				break;
			}
		}
	}
}
