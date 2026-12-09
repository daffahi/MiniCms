namespace MiniCms.Infrastructure;

public interface IViewComponentContext<TEntity>
{
    TEntity Entity { get; }
}

public class ViewComponentContext<TEntity> : IViewComponentContext<TEntity>
{
    public ViewComponentContext(TEntity entity)
    {
        Entity = entity;
    }

    public TEntity Entity { get; }
}