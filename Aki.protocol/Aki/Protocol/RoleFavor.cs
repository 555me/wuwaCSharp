using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleFavor : IMessage<RoleFavor>, IMessage, IEquatable<RoleFavor>, IDeepCloneable<RoleFavor>, IBufferMessage
{
	private static readonly MessageParser<RoleFavor> _parser = new MessageParser<RoleFavor>((Func<RoleFavor>)(() => new RoleFavor()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int ExpFieldNumber = 3;

	private int exp_;

	public const int WordIdsFieldNumber = 4;

	private static readonly FieldCodec<FavorItem> _repeated_wordIds_codec = FieldCodec.ForMessage<FavorItem>(34u, FavorItem.Parser);

	private readonly RepeatedField<FavorItem> wordIds_ = new RepeatedField<FavorItem>();

	public const int StoryIdsFieldNumber = 5;

	private static readonly FieldCodec<FavorItem> _repeated_storyIds_codec = FieldCodec.ForMessage<FavorItem>(42u, FavorItem.Parser);

	private readonly RepeatedField<FavorItem> storyIds_ = new RepeatedField<FavorItem>();

	public const int GoodsIdsFieldNumber = 6;

	private static readonly FieldCodec<FavorItem> _repeated_goodsIds_codec = FieldCodec.ForMessage<FavorItem>(50u, FavorItem.Parser);

	private readonly RepeatedField<FavorItem> goodsIds_ = new RepeatedField<FavorItem>();

	public const int FavorQuestFieldNumber = 7;

	private FavorQuest favorQuest_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleFavor> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FavorItem> WordIds => wordIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FavorItem> StoryIds => storyIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FavorItem> GoodsIds => goodsIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FavorQuest FavorQuest
	{
		get
		{
			return favorQuest_;
		}
		set
		{
			favorQuest_ = value;
		}
	}

	public static RoleFavor Create()
	{
		return new RoleFavor();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavor()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavor(RoleFavor other)
		: this()
	{
		roleId_ = other.roleId_;
		level_ = other.level_;
		exp_ = other.exp_;
		wordIds_ = other.wordIds_.Clone();
		storyIds_ = other.storyIds_.Clone();
		goodsIds_ = other.goodsIds_.Clone();
		favorQuest_ = ((other.favorQuest_ != null) ? other.favorQuest_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavor Clone()
	{
		return new RoleFavor(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavor);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavor other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!wordIds_.Equals(other.wordIds_))
		{
			return false;
		}
		if (!storyIds_.Equals(other.storyIds_))
		{
			return false;
		}
		if (!goodsIds_.Equals(other.goodsIds_))
		{
			return false;
		}
		if (!object.Equals(FavorQuest, other.FavorQuest))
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= ((object)wordIds_).GetHashCode();
		num ^= ((object)storyIds_).GetHashCode();
		num ^= ((object)goodsIds_).GetHashCode();
		if (favorQuest_ != null)
		{
			num ^= FavorQuest.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Exp);
		}
		wordIds_.WriteTo(ref output, _repeated_wordIds_codec);
		storyIds_.WriteTo(ref output, _repeated_storyIds_codec);
		goodsIds_.WriteTo(ref output, _repeated_goodsIds_codec);
		if (favorQuest_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)FavorQuest);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += wordIds_.CalculateSize(_repeated_wordIds_codec);
		num += storyIds_.CalculateSize(_repeated_storyIds_codec);
		num += goodsIds_.CalculateSize(_repeated_goodsIds_codec);
		if (favorQuest_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FavorQuest);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavor other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.Exp != 0)
		{
			Exp = other.Exp;
		}
		wordIds_.Add((IEnumerable<FavorItem>)other.wordIds_);
		storyIds_.Add((IEnumerable<FavorItem>)other.storyIds_);
		goodsIds_.Add((IEnumerable<FavorItem>)other.goodsIds_);
		if (other.favorQuest_ != null)
		{
			if (favorQuest_ == null)
			{
				FavorQuest = new FavorQuest();
			}
			FavorQuest.MergeFrom(other.FavorQuest);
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Exp = input.ReadInt32();
				break;
			case 34u:
				wordIds_.AddEntriesFrom(ref input, _repeated_wordIds_codec);
				break;
			case 42u:
				storyIds_.AddEntriesFrom(ref input, _repeated_storyIds_codec);
				break;
			case 50u:
				goodsIds_.AddEntriesFrom(ref input, _repeated_goodsIds_codec);
				break;
			case 58u:
				if (favorQuest_ == null)
				{
					FavorQuest = new FavorQuest();
				}
				input.ReadMessage((IMessage)(object)FavorQuest);
				break;
			}
		}
	}
}
