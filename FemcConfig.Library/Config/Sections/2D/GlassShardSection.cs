using FemcConfig.Library.Config.Options;

namespace FemcConfig.Library.Config.Sections;

public class GlassShardSection : ISection
{
    public string Name { get; } = Localisation.LocalisationResources.Resources.Glass_Shard;

    public string Description { get; } = Localisation.LocalisationResources.Resources.GlassShardDesc;

    public SectionCategory Category { get; } = SectionCategory.TwoD;

    public ModOption[] Options { get; }

    public GlassShardSection(AppService app)
    {
        var ctx = app.GetContext();
        this.Options =
        [
            new ModOption(ctx)
            {
                InternalName = "shard_adrien",
                Authors = [Author.Femc],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.Adrien,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.Adrien,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_ely",
                Authors = [Author.Ely],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.Ely,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.Ely,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_esa",
                Authors = [Author.Esa],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.Esa,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.Esa,
            },
			new ModOption(ctx)
			{
				InternalName = "shard_elyalt",
				Authors = [Author.Ely],
				Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.ElyAlt,
				IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.ElyAlt,
			},

			new ModOption(ctx)
			{
				InternalName = "shard_shiosakana",
				Authors = [Author.Shiosakana],
				Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.Shiosakana,
				IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.Shiosakana,
			},
            new ModOption(ctx)
            {
                InternalName = "shard_namiweiko",
                Authors = [Author.namiweiko],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.namiweiko,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.namiweiko,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_angie",
                Authors = [Author.AngieDaGorl],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.AngieDaGorl,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.AngieDaGorl,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_StupidAle",
                Authors = [Author.StupidAle],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.StupidAle,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.StupidAle,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_samy",
                Authors = [Author.samythecoolkid],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.samythecoolkid,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.samythecoolkid,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_arizno",
                Authors = [Author.Arizno],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.Arizno,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.Arizno,
            },
            new ModOption(ctx)
            {
                InternalName = "shard_p5x",
                Authors = [Author.Blackwing, Author.PatMandDX],
                Enable = (ctx) => ctx.FemcConfig.Settings.ShardTrue = Models.FemcModConfig.ShardType.p5x,
                IsEnabledFunc = (ctx) => ctx.FemcConfig.Settings.ShardTrue == Models.FemcModConfig.ShardType.p5x,
            },
        ];
    }
}
