using GenericModConfigMenu;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using Utility;

namespace ShowRealTime
{
    public class ModEntry : Mod
    {
        private TimeMenu timeMenu;
        private IModHelper helper;

        private ModConfig Config { get; set; }

        public event IsInMineEventHandler IsInMineEvent;

        private Point _size;

        public override void Entry(IModHelper helper)
        {
            this.helper = helper;
            this.Config = this.Helper.ReadConfig<ModConfig>();

            MyHelper.SetHelper(helper);
            MyLog.Monitor = this.Monitor;

            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.Player.Warped += this.OnWarped;
        }

        private void OnWarped(object? sender, WarpedEventArgs e)
        {
            //MyLog.Log($"Enter {e.NewLocation.Name}", LogLevel.Debug);
            if (e.IsLocalPlayer && CheckIsMine(e.NewLocation))
            {
                IsInMineEvent?.Invoke(true);
            }
            else
            {
                IsInMineEvent?.Invoke(false);
            }
        }

        private bool CheckIsMine(GameLocation location)
        {
            if (location.Name.Contains("UndergroundMine"))
            {
                return true;
            }
            return false;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            InitConfig();
            MySprite mySprite = Config.ShowDate ? new TimeBorderWithoutCycle() : new TimeBoarderOnlyTime();
            timeMenu = new TimeMenu(helper, Config, mySprite);
            IsInMineEvent += timeMenu.IsInMine;
        }


        #region ModConfig
        private void InitConfig()
        {
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
            {
                //MyLog.Log("Can't find the Generic Mod Config Menu API. Make sure it's installed.", LogLevel.Error);
                return;
            }


            // register mod
            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            // add options
            configMenu.AddBoolOption(
                mod: this.ModManifest,
                name: () => MyHelper.GetTranslation("Use24-HourClock"),
                tooltip: () => "If enabled, the clock will use a 24-hour format (e.g. 14:30). " +
                       "If disabled, it will use a 12-hour format with AM/PM (e.g. 2:30 PM).",
                getValue: () => this.Config.use_24_hour_Clock,
                setValue: value =>
                {
                    this.Config.use_24_hour_Clock = value;
                }
            );

            configMenu.AddBoolOption(
                mod: this.ModManifest,
                name: () => MyHelper.GetTranslation("ShowDate"),
                tooltip: () => "Restart required for changes to take effect.",
                getValue: () => this.Config.ShowDate,
                setValue: value =>
                {
                    this.Config.ShowDate = value;
                    if (timeMenu != null)
                    {
                        timeMenu.UpdateSprite(value ? new TimeBorderWithoutCycle() : new TimeBoarderOnlyTime());
                    }
                }
            );

            for (int i = 0; i < Config.ClockNum - Config.Clocks.Count; i++)
            {
                Config.Clocks.Add(new Clock());
                //MyLog.Log($"增加了一个时钟");
            }

            for (int i = 0; i < Config.Clocks.Count; i++)
            {
                int index = i;
                configMenu.AddBoolOption(
                    mod: this.ModManifest,
                    name: () => MyHelper.GetTranslation("ClockEnable").Replace("{index}", (index + 1).ToString()),
                    tooltip: () => $"If enabled, the clock will remind you at the time you set.",
                    getValue: () => this.Config.Clocks[index].UseClock,
                    setValue: value =>
                    {
                        this.Config.Clocks[index].UseClock = value;
                    }
                );

                configMenu.AddNumberOption(
                    mod: this.ModManifest,
                    name: () => MyHelper.GetTranslation("Hour"),
                    getValue: () => this.Config.Clocks[index].Hour,
                    setValue: value =>
                    {
                        this.Config.Clocks[index].Hour = value;
                    },
                    min: 0,
                    max: 23,
                    interval: 1
                );

                configMenu.AddNumberOption(
                    mod: this.ModManifest,
                    name: () => MyHelper.GetTranslation("Minute"),
                    getValue: () => this.Config.Clocks[index].Minute,
                    setValue: value =>
                    {
                        this.Config.Clocks[index].Minute = value;
                    },
                    min: 0,
                    max: 59,
                    interval: 1
                );
            }

            configMenu.AddBoolOption(
                mod: this.ModManifest,
                name: () => MyHelper.GetTranslation("SetUIPosition"),
                tooltip: () => MyHelper.GetTranslation("SetUIPositionNotice"),
                getValue: () => this.Config.SetUIPosition,
                setValue: value =>
                {
                    this.Config.SetUIPosition = value;
                }
            );

            _size = UIHelper.GetGraphicSize();

            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => "X",
                getValue: () => this.Config.PositionX,
                setValue: value =>
                {
                    this.Config.PositionX = value;
                },
                min: 0,
                interval: 10
            );

            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => "Y",
                getValue: () => this.Config.PositionY,
                setValue: value => { this.Config.PositionY = value; },
                min: 0,
                interval: 10
            );



        }
        #endregion
    }
}