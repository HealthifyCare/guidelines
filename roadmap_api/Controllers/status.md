## API Status:
- am descoperit doar mai tarziu Swagger, dar implementarea e straig forward în F#: https://fsprojects.github.io/SwaggerProvider/#/ (mai am niște modificari de facut și atunci pot genera automat schema/documentația folosind standardul pentru OpenAPI 3.0)
- ip/port: 35.239.85.34:5001 (e public acum pentru testare, dar pentru production putem doar seta firewall rules ca sa permita acces de la backend)
- end-points:
  - /users - all user ids
  - /user/userid - returs json with all known information about a particular user
  - /question/userid - returnează next question la care trebuie să răspundă un user dat fiind state-ul curent (json-ul returna conține și un questionid)
  - /answer/userid/questionid - POST method cu raspunsul JSON la întrebarea cu un questionid dat
  - /roadmap/userid - returnează roadmap-ul JSON al unui user în particular

## Eliza
- am discutat cu ea și m-am uitat și peste cum a început lucrurile
- a avut unele întrebări și idei (bune) - i-am răspuns/dat feedback
- pregătesc peste weekend (am de recuperat ore) și partea de conținut pe care ea să-l traducă pe limba user-ului

## Idei Andrei / more value
- să vedem ce vrea să mai adauge, în general e validă ideea de a implementa și altele
- am început să salvez niște resurse cu mituri medicale rezolvate de medicina modernă (inclusiv recomandări care se schimbă sau sunt în curs de schimbare - aruncați o privire peste acel articol postat de mine cu privire la dietă și conținutul de grăsimi saturate)
