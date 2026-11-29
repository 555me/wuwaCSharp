using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaChapterPbData : IMessage<CiacconaChapterPbData>, IMessage, IEquatable<CiacconaChapterPbData>, IDeepCloneable<CiacconaChapterPbData>, IBufferMessage
{
	private static readonly MessageParser<CiacconaChapterPbData> _parser = new MessageParser<CiacconaChapterPbData>((Func<CiacconaChapterPbData>)(() => new CiacconaChapterPbData()));

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int characterId_;

	public const int UnlockFieldNumber = 2;

	private bool unlock_;

	public const int ResultDatasFieldNumber = 3;

	private static readonly FieldCodec<CiacconaChapterResultPbData> _repeated_resultDatas_codec = FieldCodec.ForMessage<CiacconaChapterResultPbData>(26u, CiacconaChapterResultPbData.Parser);

	private readonly RepeatedField<CiacconaChapterResultPbData> resultDatas_ = new RepeatedField<CiacconaChapterResultPbData>();

	public const int ChoiceDatasFieldNumber = 4;

	private static readonly FieldCodec<CiacconaChapterChoicePbData> _repeated_choiceDatas_codec = FieldCodec.ForMessage<CiacconaChapterChoicePbData>(34u, CiacconaChapterChoicePbData.Parser);

	private readonly RepeatedField<CiacconaChapterChoicePbData> choiceDatas_ = new RepeatedField<CiacconaChapterChoicePbData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CiacconaChapterPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CharacterId
	{
		get
		{
			return characterId_;
		}
		set
		{
			characterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CiacconaChapterResultPbData> ResultDatas => resultDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CiacconaChapterChoicePbData> ChoiceDatas => choiceDatas_;

	public static CiacconaChapterPbData Create()
	{
		return new CiacconaChapterPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterPbData(CiacconaChapterPbData other)
		: this()
	{
		characterId_ = other.characterId_;
		unlock_ = other.unlock_;
		resultDatas_ = other.resultDatas_.Clone();
		choiceDatas_ = other.choiceDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaChapterPbData Clone()
	{
		return new CiacconaChapterPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaChapterPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaChapterPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CharacterId != other.CharacterId)
		{
			return false;
		}
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (!resultDatas_.Equals(other.resultDatas_))
		{
			return false;
		}
		if (!choiceDatas_.Equals(other.choiceDatas_))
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		num ^= ((object)resultDatas_).GetHashCode();
		num ^= ((object)choiceDatas_).GetHashCode();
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
		if (CharacterId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CharacterId);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Unlock);
		}
		resultDatas_.WriteTo(ref output, _repeated_resultDatas_codec);
		choiceDatas_.WriteTo(ref output, _repeated_choiceDatas_codec);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Unlock)
		{
			num += 2;
		}
		num += resultDatas_.CalculateSize(_repeated_resultDatas_codec);
		num += choiceDatas_.CalculateSize(_repeated_choiceDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CiacconaChapterPbData other)
	{
		if (other != null)
		{
			if (other.CharacterId != 0)
			{
				CharacterId = other.CharacterId;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			resultDatas_.Add((IEnumerable<CiacconaChapterResultPbData>)other.resultDatas_);
			choiceDatas_.Add((IEnumerable<CiacconaChapterChoicePbData>)other.choiceDatas_);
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
			case 8u:
				CharacterId = input.ReadInt32();
				break;
			case 16u:
				Unlock = input.ReadBool();
				break;
			case 26u:
				resultDatas_.AddEntriesFrom(ref input, _repeated_resultDatas_codec);
				break;
			case 34u:
				choiceDatas_.AddEntriesFrom(ref input, _repeated_choiceDatas_codec);
				break;
			}
		}
	}
}
