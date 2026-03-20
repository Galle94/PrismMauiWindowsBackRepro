# Prism MAUI Windows Back Navigation Repro

This is a minimal `Prism.DryIoc.Maui` repro for a Windows back-navigation issue.

## Scenario

- The app starts on a master page.
- The master page navigates to a detail page using Prism `NavigateAsync`.
- The detail page contains normal bound UI:
  - a red alert banner controlled by a boolean property
  - two bound item lists
- The detail page navigates back using Prism `GoBackAsync`.

## Repro Steps

1. Run the app on Windows.
2. Click `Open Detail Page`.
3. Click the back button in the top-left corner of the detail page.
4. Watch the animated back transition.

## Expected

The outgoing page should remain visually intact until it is fully off-screen.

## Actual

During the animated back transition on Windows, the outgoing page is still partially visible after its ViewModel has already been destroyed and its `BindingContext` cleared. In this repro, the detail page sets the alert banner visible immediately before calling `GoBackAsync`, so the banner appears during the transition and makes the premature teardown obvious.

The diagnostics list shows the relevant ordering:

- `TransitionDetailPage Disappearing`
- `TransitionDetailViewModel OnNavigatedFrom`
- `TransitionDetailViewModel Destroy`
- `TransitionDetailPage BindingContextChanged -> <null>`
- `TransitionDetailPage Unloaded`

## Notes

- This does not reproduce in the same sample when Prism is removed and plain MAUI `NavigationPage` navigation is used.
- The issue appears tied to Prism teardown timing on Windows during animated back navigation.
