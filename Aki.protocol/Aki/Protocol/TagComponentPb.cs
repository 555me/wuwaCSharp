using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TagComponentPb : IMessage<TagComponentPb>, IMessage, IEquatable<TagComponentPb>, IDeepCloneable<TagComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GameplayTagsFieldNumber = 1;

	private static readonly FieldCodec<GameplayTagData> _repeated_gameplayTags_codec = FieldCodec.ForMessage<GameplayTagData>(10u, GameplayTagData.Parser);

	private readonly RepeatedField<GameplayTagData> gameplayTags_ = new RepeatedField<GameplayTagData>();

	public const int EntityCommonTagsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_entityCommonTags_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> entityCommonTags_ = new RepeatedField<int>();

	public const int InitGameplayTagFieldNumber = 3;

	private bool initGameplayTag_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayTagData> GameplayTags => gameplayTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EntityCommonTags => entityCommonTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InitGameplayTag
	{
		get
		{
			return initGameplayTag_;
		}
		set
		{
			initGameplayTag_ = value;
		}
	}

	public static TagComponentPb Create()
	{
		return new TagComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TagComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TagComponentPb(TagComponentPb other)
		: this()
	{
		gameplayTags_ = other.gameplayTags_.Clone();
		entityCommonTags_ = other.entityCommonTags_.Clone();
		initGameplayTag_ = other.initGameplayTag_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TagComponentPb Clone()
	{
		return new TagComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TagComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TagComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gameplayTags_.Equals(other.gameplayTags_))
		{
			return false;
		}
		if (!entityCommonTags_.Equals(other.entityCommonTags_))
		{
			return false;
		}
		if (InitGameplayTag != other.InitGameplayTag)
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
		num ^= ((object)gameplayTags_).GetHashCode();
		num ^= ((object)entityCommonTags_).GetHashCode();
		if (InitGameplayTag)
		{
			num ^= InitGameplayTag.GetHashCode();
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
		gameplayTags_.WriteTo(ref output, _repeated_gameplayTags_codec);
		entityCommonTags_.WriteTo(ref output, _repeated_entityCommonTags_codec);
		if (InitGameplayTag)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(InitGameplayTag);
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
		num += gameplayTags_.CalculateSize(_repeated_gameplayTags_codec);
		num += entityCommonTags_.CalculateSize(_repeated_entityCommonTags_codec);
		if (InitGameplayTag)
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
	public void MergeFrom(TagComponentPb other)
	{
		if (other != null)
		{
			gameplayTags_.Add((IEnumerable<GameplayTagData>)other.gameplayTags_);
			entityCommonTags_.Add((IEnumerable<int>)other.entityCommonTags_);
			if (other.InitGameplayTag)
			{
				InitGameplayTag = other.InitGameplayTag;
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
			case 10u:
				gameplayTags_.AddEntriesFrom(ref input, _repeated_gameplayTags_codec);
				break;
			case 16u:
			case 18u:
				entityCommonTags_.AddEntriesFrom(ref input, _repeated_entityCommonTags_codec);
				break;
			case 24u:
				InitGameplayTag = input.ReadBool();
				break;
			}
		}
	}
}
