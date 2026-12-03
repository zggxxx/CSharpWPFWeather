using Step3_Weather.Command;
using Step3_Weather.Models;
using Step3_Weather.Models.VO;
using Step3_Weather.Models.Web;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Step3_Weather.ViewModels
{
	public class MainViewModel:INotifyPropertyChanged
	{
		private readonly HttpClient _httpClient = new HttpClient();
		public event PropertyChangedEventHandler? PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
		}
		private string _title = "天气";
		public string Title
		{
			get { return _title; }
		}
		private string _location = "北京";
		public string Location
		{
			get { return _location; }
			set 
			{
				_location = value; 
				OnPropertyChanged(); 
			}
		}
		private bool isLoading = false;
		public bool IsLoading
		{
			get { return isLoading; }
			set
			{
				isLoading = value;
				OnPropertyChanged();
			}
		}
		private string _loadingStatus = "未加载";
		public string LoadingStatus
		{
			get { return _loadingStatus; }
			set {  _loadingStatus = value; OnPropertyChanged(); }
		}
		public ICommand GetWeatherCommand { get; }
		public ObservableCollection<WeatherVO> Weathers { get; } = new();

		public MainViewModel()
		{
			GetWeatherCommand = new RelayCommand(_ => GetWeatherAsync(), _ => !string.IsNullOrWhiteSpace(Location) && !IsLoading);
		}
		private async Task GetWeatherAsync()
		{
			IsLoading = true;
			LoadingStatus = "正在加载天气信息...";
			Weathers.Clear();
			try
			{
				string json = await _httpClient.GetStringAsync($"http://localhost:8080/Step2Weather/weather?location={Uri.EscapeDataString(Location)}");
				var data = JsonSerializer.Deserialize<Result<Weather>>(json);
				if (data?.data?.time == null)
				{
					throw new Exception($"未查询到{Location}的天气信息");
				}
				for(int i = 0;i< data.data.time.Count; i++)
				{
					WeatherVO weather = new WeatherVO();
					weather.Time = DateTimeOffset.FromUnixTimeMilliseconds(data.data.time[i]).LocalDateTime.ToString("yyyy-MM-dd");
					weather.TemperatureMax = data.data.temperature_2m_max[i];
					weather.TemperatureMin = data.data.temperature_2m_min[i];
					Weathers.Add(weather);
				}
				LoadingStatus = "加载成功！";
			}
			catch (Exception ex) 
			{
				LoadingStatus = $"加载失败：{ex.Message}";
			}
			finally
			{
				IsLoading = false;
			}
		}

	}
}
