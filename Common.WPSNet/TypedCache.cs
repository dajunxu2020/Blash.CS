namespace WPSNET.Common
{
  public class TypedCache
  {
      private readonly Dictionary<Type, object> _dict = new();
      private readonly Dictionary<Type, Func<object>> _loaders = new();

      public void Register<T>(Func<T> loader) where T : class
      {
          _loaders[typeof(T)] = () => loader();
      }

      public T Get<T>() where T : class
      {
          var type = typeof(T);

          if (!_dict.ContainsKey(type) && _loaders.TryGetValue(type, out var loader))
              _dict[type] = loader();

          return _dict.TryGetValue(type, out var val)
              ? (T)val
              : throw new InvalidOperationException($"No loader registered for {type.Name}");
      }

      public void Invalidate<T>() => _dict.Remove(typeof(T));

      public void InvalidateAll() => _dict.Clear();
  }
  /*
   *      Usage
   * /
          var _cache = new TypedCache();

          // One param
          _cache.Register(() => Aircraft.GetList(_Manual));

          // Two params
          _cache.Register(() => Engine.GetList(_Manual, _someFilter));

          // No params
          _cache.Register(() => Part.GetAll());

          // Dictionary
          _cache.Register(() => Aircraft.GetDictionary(_Manual, _year));

          var list = _cache.Get<List<Aircraft>>();
  */

}