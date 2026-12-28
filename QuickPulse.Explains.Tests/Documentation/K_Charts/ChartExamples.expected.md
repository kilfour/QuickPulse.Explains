# Chart Examples
## Line chart with a fixed range
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute" [1, 2, 3]
    y-axis "Milliseconds" 0 --> 100
    line "Before" [80, 52, 64]
    line "After" [60, 45, 50]
```
## Bar chart with automatic bounds
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute / series" ["Minute 1/1", "Minute 1/2", "Minute 2/1", "Minute 2/2", "Minute 3/1", "Minute 3/2"]
    y-axis "Milliseconds"
    bar [80, 60, 52, 45, 64, 50]
```

**/1** Before · **/2** After

